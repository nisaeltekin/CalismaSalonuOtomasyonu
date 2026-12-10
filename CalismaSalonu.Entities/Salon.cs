namespace CalismaSalonu.Entities;

public class Salon : BaseEntity
{
    private string _ad = string.Empty;

    public string Ad
    {
        get => _ad;
        set => _ad = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Salon adı boş bırakılamaz.")
            : value.Trim();
    }

    public SalonTuru Tur { get; set; } = SalonTuru.Sessiz;
    public string? Aciklama { get; set; }

    public ICollection<Masa> Masalar { get; set; } = new List<Masa>();

    public int MasaSayisi => Masalar.Count(m => m.Aktif);

    public override string ToString() => Ad;
}