using CalismaSalonu.DataAccess;
using CalismaSalonu.Entities;

namespace CalismaSalonu.Business;

public record DashboardOzeti(
    int ToplamMasa,
    int DoluMasa,
    double DolulukOrani,
    int AktifAboneSayisi,
    decimal BugunkuGelir,
    decimal BuAykiGelir,
    int BugunkuOturumSayisi,
    int BekleyenRezervasyon,
    List<UyeAbonelik> BitmekUzereOlanlar);

public class IstatistikService
{
    private readonly MasaRepository _masaRepo = new();
    private readonly OturumRepository _oturumRepo = new();
    private readonly UyeRepository _uyeRepo = new();
    private readonly OdemeRepository _odemeRepo = new();
    private readonly RezervasyonRepository _rezervasyonRepo = new();
    private readonly UyeAbonelikRepository _abonelikRepo = new();

    public DashboardOzeti Ozet()
    {
        new OturumService().SuresiDolanlariKapat();
        var simdi = DateTime.Now;
        var bugun = DateTime.Today;
        var ayBasi = new DateTime(bugun.Year, bugun.Month, 1);

        int toplamMasa = _masaRepo.GetirTumu().Count;
        int doluMasa = _oturumRepo.GetirAktifOturumlar().Count;

        return new DashboardOzeti(
            ToplamMasa: toplamMasa,
            DoluMasa: doluMasa,
            DolulukOrani: toplamMasa == 0 ? 0 : Math.Round(100.0 * doluMasa / toplamMasa, 1),
            AktifAboneSayisi: _uyeRepo.GetirTumuAboneliklerle().Count(u => u.GecerliAbonelik(simdi) is not null),
            BugunkuGelir: _odemeRepo.ToplamTutar(bugun, bugun.AddDays(1)),
            BuAykiGelir: _odemeRepo.ToplamTutar(ayBasi, ayBasi.AddMonths(1)),
            BugunkuOturumSayisi: _oturumRepo.GetirTarihAraliginda(bugun, bugun.AddDays(1)).Count,
            BekleyenRezervasyon: _rezervasyonRepo.Bul(r => r.Aktif && r.Durum == RezervasyonDurumu.Bekliyor
                                                         && r.BitisZamani >= simdi).Count,
            BitmekUzereOlanlar: _abonelikRepo.GetirBitmekUzereOlanlar(3));
    }

    /// <summary>Son X günde hangi saatte kaç giriş yapıldı (saat → giriş sayısı).</summary>
    public Dictionary<int, int> SaatlikYogunluk(int gunSayisi)
    {
        var oturumlar = _oturumRepo.GetirTarihAraliginda(DateTime.Today.AddDays(-gunSayisi), DateTime.Today.AddDays(1));
        return Enumerable.Range(0, 24)
            .ToDictionary(saat => saat, saat => oturumlar.Count(o => o.GirisZamani.Hour == saat));
    }

    /// <summary>Son X günün günlük gelirleri (tarih → tutar).</summary>
    public Dictionary<DateTime, decimal> GunlukGelir(int gunSayisi)
    {
        var baslangic = DateTime.Today.AddDays(-(gunSayisi - 1));
        var odemeler = _odemeRepo.GetirTarihAraliginda(baslangic, DateTime.Today.AddDays(1));
        return Enumerable.Range(0, gunSayisi)
            .Select(i => baslangic.AddDays(i))
            .ToDictionary(gun => gun, gun => odemeler.Where(o => o.OdemeTarihi.Date == gun).Sum(o => o.Tutar));
    }
}