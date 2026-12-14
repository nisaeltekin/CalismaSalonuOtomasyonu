namespace CalismaSalonu.Entities;

public class Uye : Kisi
{
    private string _tcKimlikNo = string.Empty;

    public string TcKimlikNo
    {
        get => _tcKimlikNo;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length != 11
                || !value.All(char.IsDigit) || value[0] == '0')
                throw new ArgumentException("TC Kimlik No 11 haneli olmalı ve 0 ile başlamamalıdır.");
            _tcKimlikNo = value;
        }
    }

    public DateTime? DogumTarihi { get; set; }
    public string? OkulBolum { get; set; }
    public string? Notlar { get; set; }

    // İlişkiler (bir üyenin birden çok aboneliği, oturumu, rezervasyonu, ödemesi olabilir)
    public ICollection<UyeAbonelik> Abonelikler { get; set; } = new List<UyeAbonelik>();
    public ICollection<Oturum> Oturumlar { get; set; } = new List<Oturum>();
    public ICollection<Rezervasyon> Rezervasyonlar { get; set; } = new List<Rezervasyon>();
    public ICollection<Odeme> Odemeler { get; set; } = new List<Odeme>();

    public override string RolAciklamasi => "Üye";

    /// <summary>
    /// Verilen anda geçerli olan aboneliği döndürür, yoksa null.
    /// Süreli paket (günlük/aylık) varsa önce o seçilir, böylece üye boşuna ücret ödemez.
    /// </summary>
    public UyeAbonelik? GecerliAbonelik(DateTime an) =>
        Abonelikler
            .Where(a => a.GecerliMi(an))
            .OrderBy(a => a.BitisTarihi is null)     // önce süreli paketler
            .ThenBy(a => a.IlkGirisBekleniyor)       // önce başlamış olanlar
            .ThenBy(a => a.IlkGirisBekleniyor ? a.BaslangicTarihi : DateTime.MinValue)   // bekleyenlerden önce satılan
            .ThenByDescending(a => a.BitisTarihi)
            .FirstOrDefault();
}