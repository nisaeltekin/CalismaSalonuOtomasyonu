namespace CalismaSalonu.Entities;

public class Oturum : BaseEntity
{
    public int UyeId { get; set; }
    public Uye Uye { get; set; } = null!;

    public int MasaId { get; set; }
    public Masa Masa { get; set; } = null!;

    /// <summary>Oturumun hangi abonelik kapsamında açıldığı.</summary>
    public int? UyeAbonelikId { get; set; }
    public UyeAbonelik? UyeAbonelik { get; set; }

    public DateTime GirisZamani { get; set; } = DateTime.Now;
    public DateTime? CikisZamani { get; set; }

    /// <summary>
    /// Süreli paketle (günlük/haftalık/aylık) açılan oturumlarda masanın üyeye ayrıldığı son an.
    /// Bu zaman gelince oturum otomatik kapanır. Saatlik pakette null'dır.
    /// </summary>
    public DateTime? PlanlananBitis { get; set; }
    public decimal Ucret { get; set; }

    public bool DevamEdiyorMu => CikisZamani is null;

    public TimeSpan Sure => (CikisZamani ?? DateTime.Now) - GirisZamani;

    /// <summary>Oturumu kapatır. Kurallar nesnenin içinde korunur (kapsülleme).</summary>
    public void Kapat(DateTime cikis, decimal ucret)
    {
        if (!DevamEdiyorMu)
            throw new InvalidOperationException("Bu oturum zaten kapatılmış.");
        if (cikis < GirisZamani)
            throw new ArgumentException("Çıkış zamanı giriş zamanından önce olamaz.");

        CikisZamani = cikis;
        Ucret = ucret;
    }
}