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

    /// <summary>Kat planının çizim alanı boyutu (plan birimi).</summary>
    public int PlanGenislik { get; set; } = 600;
    public int PlanYukseklik { get; set; } = 400;

    public ICollection<Masa> Masalar { get; set; } = new List<Masa>();
    public ICollection<PlanOgesi> PlanOgeleri { get; set; } = new List<PlanOgesi>();

    public int MasaSayisi => Masalar.Count(m => m.Aktif);

    public override string ToString() => Ad;
}