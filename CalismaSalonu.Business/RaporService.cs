using System.ComponentModel;
using CalismaSalonu.DataAccess;
using CalismaSalonu.Entities;

namespace CalismaSalonu.Business;

public record GunlukGelirSatiri(
    [property: DisplayName("Tarih")] DateTime Tarih,
    [property: DisplayName("Ödeme Sayısı")] int OdemeSayisi,
    [property: DisplayName("Toplam")] decimal Toplam);

public record YontemSatiri(
    [property: DisplayName("Ödeme Yöntemi")] string Yontem,
    [property: DisplayName("Adet")] int Adet,
    [property: DisplayName("Toplam")] decimal Toplam);

public record GelirKalemiSatiri(
    [property: DisplayName("Gelir Kalemi")] string Kalem,
    [property: DisplayName("Adet")] int Adet,
    [property: DisplayName("Toplam")] decimal Toplam);

/// <summary>Ödeme verilerini gruplayıp özet raporlar üretir (LINQ GroupBy).</summary>
public class RaporService
{
    private readonly OdemeRepository _odemeRepo = new();

    public List<Odeme> Odemeler(DateTime baslangic, DateTime bitis) =>
        _odemeRepo.GetirTarihAraliginda(baslangic, bitis);

    public List<GunlukGelirSatiri> GunlukGelir(DateTime baslangic, DateTime bitis) =>
        Odemeler(baslangic, bitis)
            .GroupBy(o => o.OdemeTarihi.Date)
            .OrderBy(g => g.Key)
            .Select(g => new GunlukGelirSatiri(g.Key, g.Count(), g.Sum(o => o.Tutar)))
            .ToList();

    public List<YontemSatiri> YontemeGore(DateTime baslangic, DateTime bitis) =>
        Odemeler(baslangic, bitis)
            .GroupBy(o => o.Yontem)
            .OrderByDescending(g => g.Sum(o => o.Tutar))
            .Select(g => new YontemSatiri(YontemMetni(g.Key), g.Count(), g.Sum(o => o.Tutar)))
            .ToList();

    /// <summary>Gelirin kaynağına göre dağılımı: hangi paketten, ya da saatlik kullanımdan.</summary>
    public List<GelirKalemiSatiri> GelirKalemleri(DateTime baslangic, DateTime bitis) =>
        Odemeler(baslangic, bitis)
            .GroupBy(o => o.UyeAbonelik?.Paket.Ad
                          ?? (o.OturumId is not null ? "Saatlik kullanım ücretleri" : "Diğer"))
            .OrderByDescending(g => g.Sum(o => o.Tutar))
            .Select(g => new GelirKalemiSatiri(g.Key, g.Count(), g.Sum(o => o.Tutar)))
            .ToList();

    public static string YontemMetni(OdemeYontemi yontem) => yontem switch
    {
        OdemeYontemi.Nakit => "Nakit",
        OdemeYontemi.KrediKarti => "Kredi Kartı",
        OdemeYontemi.Havale => "Havale",
        _ => yontem.ToString()
    };
}