namespace CalismaSalonu.Entities;

public class Rezervasyon : BaseEntity
{
    public int UyeId { get; set; }
    public Uye Uye { get; set; } = null!;

    public int MasaId { get; set; }
    public Masa Masa { get; set; } = null!;

    public DateTime BaslangicZamani { get; set; }
    public DateTime BitisZamani { get; set; }
    public RezervasyonDurumu Durum { get; set; } = RezervasyonDurumu.Bekliyor;
    public string? Not { get; set; }

    /// <summary>Verilen zaman aralığı bu rezervasyonla çakışıyor mu?</summary>
    public bool CakisiyorMu(DateTime baslangic, DateTime bitis) =>
        Durum == RezervasyonDurumu.Bekliyor
        && baslangic < BitisZamani
        && bitis > BaslangicZamani;
}