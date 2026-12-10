using CalismaSalonu.DataAccess;
using CalismaSalonu.Entities;

namespace CalismaSalonu.Business;

/// <summary>Çıkış işleminin sonucu (ekranda özet göstermek için).</summary>
public record CikisSonucu(string UyeAdi, string MasaNo, TimeSpan Sure, decimal Ucret, string PaketTuru);

public class OturumService
{
    private readonly OturumRepository _oturumRepo = new();
    private readonly UyeRepository _uyeRepo = new();
    private readonly MasaRepository _masaRepo = new();
    private readonly RezervasyonRepository _rezervasyonRepo = new();
    private readonly OdemeRepository _odemeRepo = new();

    public List<Oturum> AktifOturumlar() => _oturumRepo.GetirAktifOturumlar();

    public Oturum Getir(int oturumId) =>
        _oturumRepo.GetirDetayli(oturumId) ?? throw new IsKuraliException("Oturum bulunamadı.");

    /// <summary>Çıkış yapılmadan önce ekranda gösterilecek tahmini ücret (polimorfik hesap).</summary>
    public decimal TahminiUcret(Oturum oturum) =>
        oturum.UyeAbonelik?.Paket.OturumUcretiHesapla(DateTime.Now - oturum.GirisZamani) ?? 0m;

    public List<Oturum> TarihAraliginda(DateTime baslangic, DateTime bitis) =>
        _oturumRepo.GetirTarihAraliginda(baslangic, bitis);

    /// <summary>Üyeyi masaya oturtur (check-in).</summary>
    public Oturum GirisYap(int uyeId, int masaId)
    {
        var uye = _uyeRepo.GetirAboneliklerle(uyeId) ?? throw new IsKuraliException("Üye bulunamadı.");
        var masa = _masaRepo.GetirId(masaId) ?? throw new IsKuraliException("Masa bulunamadı.");
        if (!uye.Aktif || !masa.Aktif)
            throw new IsKuraliException("Pasif bir üye veya masa için işlem yapılamaz.");

        if (_oturumRepo.GetirUyeninAktifOturumu(uyeId) is { } mevcut)
            throw new IsKuraliException($"{uye.AdSoyad} zaten {mevcut.Masa.MasaNo} masasında oturuyor.");

        if (_oturumRepo.GetirMasaninAktifOturumu(masaId) is not null)
            throw new MasaDoluException(masa.MasaNo);

        var simdi = DateTime.Now;

        // Masa şu an rezerveyse sadece rezervasyon sahibi oturabilir
        var rezervasyon = _rezervasyonRepo.GetirMasaninBekleyenleri(masaId)
            .FirstOrDefault(r => r.CakisiyorMu(simdi, simdi.AddMinutes(1)));
        if (rezervasyon is not null && rezervasyon.UyeId != uyeId)
            throw new IsKuraliException($"{masa.MasaNo} masası şu an başka bir üye adına rezerve edilmiş.");

        var abonelik = uye.GecerliAbonelik(simdi) ?? throw new GecerliAbonelikYokException(uye.AdSoyad);

        var oturum = new Oturum
        {
            UyeId = uyeId,
            MasaId = masaId,
            UyeAbonelikId = abonelik.Id,
            GirisZamani = simdi
        };
        _oturumRepo.Ekle(oturum);

        if (rezervasyon is not null)
        {
            rezervasyon.Durum = RezervasyonDurumu.Tamamlandi;
            _rezervasyonRepo.Guncelle(rezervasyon);
        }
        return oturum;
    }

    /// <summary>Üyenin çıkışını yapar, ücreti hesaplar ve gerekirse ödeme kaydı açar.</summary>
    public CikisSonucu CikisYap(int oturumId, OdemeYontemi yontem)
    {
        var oturum = _oturumRepo.GetirDetayli(oturumId) ?? throw new IsKuraliException("Oturum bulunamadı.");
        var simdi = DateTime.Now;
        var paket = oturum.UyeAbonelik?.Paket;

        // ÇOK BİÇİMLİLİK: paket Saatlik mi Süreli mi bilmeden aynı metodu çağırıyoruz,
        // doğru hesaplamayı nesnenin kendisi yapıyor.
        decimal ucret = paket?.OturumUcretiHesapla(simdi - oturum.GirisZamani) ?? 0m;

        oturum.Kapat(simdi, ucret);
        _oturumRepo.Guncelle(oturum);

        if (ucret > 0)
        {
            _odemeRepo.Ekle(new Odeme
            {
                UyeId = oturum.UyeId,
                PersonelId = AktifKullanici.Personel?.Id,
                Tutar = ucret,
                Yontem = yontem,
                OturumId = oturum.Id,
                Aciklama = $"{oturum.Masa.MasaNo} masası saatlik kullanım"
            });
        }

        return new CikisSonucu(oturum.Uye.AdSoyad, oturum.Masa.MasaNo, oturum.Sure, ucret, paket?.TurAdi ?? "-");
    }
}