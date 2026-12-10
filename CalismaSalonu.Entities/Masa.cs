namespace CalismaSalonu.Entities;

/// <summary>Salondaki tek kişilik çalışma yeri (masa + sandalye).</summary>
public class Masa : BaseEntity
{
    private string _masaNo = string.Empty;
    private string _grup = string.Empty;
    private int _x;
    private int _y;
    private int _boyut = 14;
    private int _sandalyeYonu;

    public string MasaNo
    {
        get => _masaNo;
        set => _masaNo = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Masa numarası boş bırakılamaz.")
            : value.Trim().ToUpperInvariant();
    }

    /// <summary>Masanın ait olduğu blok veya grup (ör. "A blok", "Oda 3", "Yuvarlak 2").</summary>
    public string Grup
    {
        get => _grup;
        set => _grup = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Masa grubu boş bırakılamaz.")
            : value.Trim();
    }

    public int SalonId { get; set; }
    public Salon Salon { get; set; } = null!;

    /// <summary>Plan üzerindeki konum: masanın merkez noktası (plan birimi).</summary>
    public int X
    {
        get => _x;
        set => _x = value < 0 ? throw new ArgumentException("X konumu negatif olamaz.") : value;
    }

    public int Y
    {
        get => _y;
        set => _y = value < 0 ? throw new ArgumentException("Y konumu negatif olamaz.") : value;
    }

    /// <summary>Masanın plan üzerindeki kenar uzunluğu.</summary>
    public int Boyut
    {
        get => _boyut;
        set => _boyut = value is < 8 or > 40
            ? throw new ArgumentException("Masa boyutu 8 ile 40 arasında olmalıdır.")
            : value;
    }

    /// <summary>Sandalyenin masaya göre yönü (derece): 0 = üst, 90 = sağ, 180 = alt, 270 = sol.</summary>
    public int SandalyeYonu
    {
        get => _sandalyeYonu;
        set => _sandalyeYonu = value is < 0 or > 359
            ? throw new ArgumentException("Sandalye yönü 0 ile 359 derece arasında olmalıdır.")
            : value;
    }

    public bool PrizVar { get; set; } = true;
    public bool CamKenari { get; set; }

    public ICollection<Oturum> Oturumlar { get; set; } = new List<Oturum>();
    public ICollection<Rezervasyon> Rezervasyonlar { get; set; } = new List<Rezervasyon>();

    /// <summary>Devam eden bir oturum varsa masa doludur.</summary>
    public bool DoluMu => Oturumlar.Any(o => o.DevamEdiyorMu);

    public override string ToString() => MasaNo;
}