namespace CalismaSalonu.Entities;

/// <summary>
/// Salon planındaki masa dışı öğeler: zemin, duvar, pencere, kapı, oda ve yazılar.
/// Etiket türünde X/Y yazının merkezidir; diğerlerinde dikdörtgenin sol üst köşesidir.
/// </summary>
public class PlanOgesi : BaseEntity
{
    public int SalonId { get; set; }
    public Salon Salon { get; set; } = null!;

    public PlanOgesiTuru Tur { get; set; }

    public int X { get; set; }
    public int Y { get; set; }
    public int Genislik { get; set; }
    public int Yukseklik { get; set; }

    /// <summary>Kapı adı, oda adı veya etiket yazısı. Satır atlamak için \n kullanılabilir.</summary>
    public string? Metin { get; set; }
}