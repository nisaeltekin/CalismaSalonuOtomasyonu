using CalismaSalonu.DataAccess;
using CalismaSalonu.Entities;

namespace CalismaSalonu.Business;

public class RezervasyonService
{
    private readonly RezervasyonRepository _rezervasyonRepo = new();
    private readonly MasaRepository _masaRepo = new();
    private readonly UyeRepository _uyeRepo = new();
    private readonly OturumRepository _oturumRepo = new();

    /// <summary>Çok günlü rezervasyonlarda (örn. 3 günlük paket) izin verilen en uzun süre.</summary>
    public const int EnUzunRezervasyonGunu = 31;

    public List<Rezervasyon> Listele(DateTime baslangic, DateTime bitis) =>
        _rezervasyonRepo.GetirTarihAraliginda(baslangic, bitis);

    public Rezervasyon Olustur(int uyeId, int masaId, DateTime baslangic, DateTime bitis, string? not)
    {
        if (bitis <= baslangic)
            throw new IsKuraliException("Bitiş saati başlangıç saatinden sonra olmalıdır.");
        if (baslangic < DateTime.Now.AddMinutes(-5))
            throw new IsKuraliException("Geçmiş bir zamana rezervasyon yapılamaz.");
        if ((bitis - baslangic).TotalDays > EnUzunRezervasyonGunu)
            throw new IsKuraliException($"Bir rezervasyon en fazla {EnUzunRezervasyonGunu} gün olabilir.");

        _ = _uyeRepo.GetirId(uyeId) ?? throw new IsKuraliException("Üye bulunamadı.");
        var masa = _masaRepo.GetirId(masaId) ?? throw new IsKuraliException("Masa bulunamadı.");

        // Masa paketli bir üyeye ayrılmışsa, paket bitmeden rezervasyon yapılamaz
        if (_oturumRepo.GetirMasaninAktifOturumu(masaId) is { PlanlananBitis: { } ayrilmaBitisi }
            && baslangic < ayrilmaBitisi)
            throw new IsKuraliException(
                $"{masa.MasaNo} numaralı masa {ayrilmaBitisi:dd.MM.yyyy HH:mm} tarihine kadar paketli bir üyeye ayrılmış.");

        if (_rezervasyonRepo.GetirMasaninBekleyenleri(masaId).Any(r => r.CakisiyorMu(baslangic, bitis)))
            throw new RezervasyonCakismaException(masa.MasaNo, baslangic, bitis);

        if (_rezervasyonRepo.VarMi(r => r.Aktif && r.UyeId == uyeId
                && r.Durum == RezervasyonDurumu.Bekliyor
                && baslangic < r.BitisZamani && bitis > r.BaslangicZamani))
            throw new IsKuraliException("Üyenin bu saat aralığında başka bir rezervasyonu var.");

        var rezervasyon = new Rezervasyon
        {
            UyeId = uyeId,
            MasaId = masaId,
            BaslangicZamani = baslangic,
            BitisZamani = bitis,
            Not = not
        };
        _rezervasyonRepo.Ekle(rezervasyon);
        return rezervasyon;
    }

    public void DurumDegistir(int rezervasyonId, RezervasyonDurumu yeniDurum)
    {
        var r = _rezervasyonRepo.GetirId(rezervasyonId) ?? throw new IsKuraliException("Rezervasyon bulunamadı.");
        if (r.Durum != RezervasyonDurumu.Bekliyor)
            throw new IsKuraliException("Sadece bekleyen rezervasyonların durumu değiştirilebilir.");
        if (yeniDurum == RezervasyonDurumu.Gelmedi && r.BaslangicZamani > DateTime.Now)
            throw new IsKuraliException(
                $"Rezervasyon henüz başlamadı ({r.BaslangicZamani:dd.MM.yyyy HH:mm}). " +
                "Üye gelmeyecekse rezervasyonu iptal edebilirsiniz.");
        r.Durum = yeniDurum;
        _rezervasyonRepo.Guncelle(r);
    }

    /// <summary>
    /// Üye rezervasyonuna geldi: masaya oturtulur (masa dolu görünür) ve rezervasyon tamamlanır.
    /// Paket ve masa kuralları oturum açarken OturumService tarafından kontrol edilir.
    /// </summary>
    public Oturum GeldiIsaretle(int rezervasyonId)
    {
        var r = _rezervasyonRepo.GetirId(rezervasyonId) ?? throw new IsKuraliException("Rezervasyon bulunamadı.");
        if (r.Durum != RezervasyonDurumu.Bekliyor)
            throw new IsKuraliException("Sadece bekleyen rezervasyonlar \"geldi\" olarak işaretlenebilir.");
        if (r.BaslangicZamani > DateTime.Now.AddHours(1))
            throw new IsKuraliException(
                $"Rezervasyon {r.BaslangicZamani:dd.MM.yyyy HH:mm} tarihinde başlıyor. " +
                "Üye en erken başlangıçtan 1 saat önce masaya oturtulabilir.");

        var oturum = new OturumService().GirisYap(r.UyeId, r.MasaId);

        // GirisYap rezervasyonu tamamlamadıysa (erken gelişte) burada tamamlanır
        var guncel = _rezervasyonRepo.GetirId(rezervasyonId);
        if (guncel is { Durum: RezervasyonDurumu.Bekliyor })
        {
            guncel.Durum = RezervasyonDurumu.Tamamlandi;
            _rezervasyonRepo.Guncelle(guncel);
        }
        return oturum;
    }

    /// <summary>Süresi geçmiş ve kullanılmamış rezervasyonları "Gelmedi" yapar.</summary>
    public int SuresiGecenleriGuncelle()
    {
        var simdi = DateTime.Now;
        var gecenler = _rezervasyonRepo.Bul(r => r.Aktif && r.Durum == RezervasyonDurumu.Bekliyor
                                               && r.BitisZamani < simdi);
        foreach (var r in gecenler)
        {
            r.Durum = RezervasyonDurumu.Gelmedi;
            _rezervasyonRepo.Guncelle(r);
        }
        return gecenler.Count;
    }
}