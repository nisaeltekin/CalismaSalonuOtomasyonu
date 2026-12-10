namespace CalismaSalonu.Entities;

public class Personel : Kisi
{
    private string _kullaniciAdi = string.Empty;

    public string KullaniciAdi
    {
        get => _kullaniciAdi;
        set => _kullaniciAdi = BosOlamaz(value, "Kullanıcı adı").ToLowerInvariant();
    }

    /// <summary>Şifre asla düz metin tutulmaz, sadece hash'i saklanır.</summary>
    public string SifreHash { get; set; } = string.Empty;

    public PersonelRol Rol { get; set; } = PersonelRol.Gorevli;

    public ICollection<Odeme> AldigiOdemeler { get; set; } = new List<Odeme>();

    public bool YoneticiMi => Rol == PersonelRol.Yonetici;

    public override string RolAciklamasi => YoneticiMi ? "Yönetici" : "Görevli";
}