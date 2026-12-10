namespace CalismaSalonu.Entities;

public class Masa : BaseEntity
{
    private string _masaNo = string.Empty;
    private int _satir;
    private int _sutun;

    public string MasaNo
    {
        get => _masaNo;
        set => _masaNo = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Masa numarası boş bırakılamaz.")
            : value.Trim().ToUpperInvariant();
    }

    public int SalonId { get; set; }
    public Salon Salon { get; set; } = null!;

    /// <summary>Görsel salon planındaki konumu (satır/sütun).</summary>
    public int Satir
    {
        get => _satir;
        set => _satir = value < 0 ? throw new ArgumentException("Satır negatif olamaz.") : value;
    }

    public int Sutun
    {
        get => _sutun;
        set => _sutun = value < 0 ? throw new ArgumentException("Sütun negatif olamaz.") : value;
    }

    public bool PrizVar { get; set; } = true;
    public bool CamKenari { get; set; }

    public ICollection<Oturum> Oturumlar { get; set; } = new List<Oturum>();
    public ICollection<Rezervasyon> Rezervasyonlar { get; set; } = new List<Rezervasyon>();

    /// <summary>Devam eden bir oturum varsa masa doludur.</summary>
    public bool DoluMu => Oturumlar.Any(o => o.DevamEdiyorMu);

    public override string ToString() => MasaNo;
}