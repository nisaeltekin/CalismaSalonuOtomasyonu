namespace CalismaSalonu.Entities;

public class Odeme : BaseEntity
{
    private decimal _tutar;

    public int UyeId { get; set; }
    public Uye Uye { get; set; } = null!;

    /// <summary>Ödemeyi alan personel.</summary>
    public int? PersonelId { get; set; }
    public Personel? Personel { get; set; }

    public decimal Tutar
    {
        get => _tutar;
        set => _tutar = value <= 0 ? throw new ArgumentException("Ödeme tutarı sıfırdan büyük olmalıdır.") : value;
    }

    public DateTime OdemeTarihi { get; set; } = DateTime.Now;
    public OdemeYontemi Yontem { get; set; } = OdemeYontemi.Nakit;
    public string? Aciklama { get; set; }

    // Ödeme bir paket satışına ya da bir saatlik oturuma ait olabilir
    public int? UyeAbonelikId { get; set; }
    public UyeAbonelik? UyeAbonelik { get; set; }

    public int? OturumId { get; set; }
    public Oturum? Oturum { get; set; }
}