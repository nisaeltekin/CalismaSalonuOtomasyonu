namespace CalismaSalonu.Entities;

/// <summary>
/// Tüm paket türlerinin soyut atası.
/// Ücret ve bitiş tarihi hesaplaması her paket türünde FARKLI çalışır (polymorphism):
/// iş katmanı paketin türünü bilmeden sadece paket.OturumUcretiHesapla(...) çağırır.
/// </summary>
public abstract class AbonelikPaketi : BaseEntity
{
    private string _ad = string.Empty;
    private decimal _fiyat;

    public string Ad
    {
        get => _ad;
        set => _ad = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Paket adı boş bırakılamaz.")
            : value.Trim();
    }

    public decimal Fiyat
    {
        get => _fiyat;
        set => _fiyat = value < 0 ? throw new ArgumentException("Fiyat negatif olamaz.") : value;
    }

    public string? Aciklama { get; set; }

    public ICollection<UyeAbonelik> UyeAbonelikleri { get; set; } = new List<UyeAbonelik>();

    public abstract string TurAdi { get; }

    /// <summary>Paket satın alındığında bitiş tarihini hesaplar. Süresiz paketlerde null.</summary>
    public abstract DateTime? BitisTarihiHesapla(DateTime baslangic);

    /// <summary>Bir oturumun (giriş-çıkış arası) ücretini hesaplar.</summary>
    public abstract decimal OturumUcretiHesapla(TimeSpan sure);

    public override string ToString() => $"{Ad} ({TurAdi}) - {Fiyat:C2}";
}