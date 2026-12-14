namespace CalismaSalonu.Entities;

/// <summary>Bir üyenin satın aldığı paket kaydı (Uye ile AbonelikPaketi arasındaki ilişki).</summary>
public class UyeAbonelik : BaseEntity
{
    public int UyeId { get; set; }
    public Uye Uye { get; set; } = null!;

    public int PaketId { get; set; }
    public AbonelikPaketi Paket { get; set; } = null!;

    public DateTime BaslangicTarihi { get; set; } = DateTime.Now;
    public DateTime? BitisTarihi { get; set; }
    public decimal OdenenTutar { get; set; }

    /// <summary>
    /// Süreli paket satıldı ama üye henüz masaya oturmadı: paketin süresi satış anında değil,
    /// üyenin ilk girişinde başlar (bkz. Baslat). Bu sırada paket geçerli sayılır.
    /// </summary>
    public bool IlkGirisBekleniyor { get; set; }

    public bool GecerliMi(DateTime an) =>
        Aktif && (IlkGirisBekleniyor || (an >= BaslangicTarihi && (BitisTarihi is null || an <= BitisTarihi)));

    /// <summary>Süreli paketlerde kalan gün, süresizlerde null.</summary>
    public int? KalanGun(DateTime an) =>
        BitisTarihi is null || IlkGirisBekleniyor ? null : Math.Max(0, (BitisTarihi.Value.Date - an.Date).Days);

    /// <summary>Paketin süresini üyenin ilk giriş anından başlatır (Paket yüklü olmalıdır).</summary>
    public void Baslat(DateTime an)
    {
        if (!IlkGirisBekleniyor) return;
        BaslangicTarihi = an;
        BitisTarihi = Paket.BitisTarihiHesapla(an);   // polimorfik çağrı
        IlkGirisBekleniyor = false;
    }
}