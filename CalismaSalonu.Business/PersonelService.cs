using CalismaSalonu.DataAccess;
using CalismaSalonu.Entities;

namespace CalismaSalonu.Business;

public class PersonelService : BaseService<Personel>
{
    private readonly PersonelRepository _repo;

    public PersonelService() : this(new PersonelRepository()) { }

    public PersonelService(PersonelRepository repo) : base(repo)
    {
        _repo = repo;
    }

    public Personel GirisYap(string kullaniciAdi, string sifre)
    {
        if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre))
            throw new IsKuraliException("Kullanıcı adı ve şifre boş bırakılamaz.");

        var personel = _repo.GetirKullaniciAdiyla(kullaniciAdi);
        if (personel is null || !SifreHelper.Dogrula(sifre, personel.SifreHash))
            throw new IsKuraliException("Kullanıcı adı veya şifre hatalı.");

        AktifKullanici.Ayarla(personel);
        return personel;
    }

    /// <summary>Personel eklerken şifre zorunludur; bu yüzden ayrı bir metot.</summary>
    public void Ekle(Personel personel, string sifre)
    {
        AktifKullanici.YoneticiKontrol();
        personel.SifreHash = SifreHelper.HashOlustur(sifre);
        base.Ekle(personel);
    }

    public override void Ekle(Personel personel) =>
        throw new InvalidOperationException("Personel eklerken Ekle(personel, sifre) kullanılmalıdır.");

    public override void Guncelle(Personel personel)
    {
        AktifKullanici.YoneticiKontrol();
        base.Guncelle(personel);
    }

    public void SifreDegistir(int personelId, string eskiSifre, string yeniSifre)
    {
        var personel = Getir(personelId);
        if (!SifreHelper.Dogrula(eskiSifre, personel.SifreHash))
            throw new IsKuraliException("Mevcut şifre hatalı.");

        personel.SifreHash = SifreHelper.HashOlustur(yeniSifre);
        Repository.Guncelle(personel);
    }

    protected override void Dogrula(Personel p, bool yeniKayit)
    {
        if (_repo.VarMi(x => x.KullaniciAdi == p.KullaniciAdi && x.Id != p.Id))
            throw new IsKuraliException($"'{p.KullaniciAdi}' kullanıcı adı zaten kullanılıyor.");
        if (string.IsNullOrEmpty(p.SifreHash))
            throw new IsKuraliException("Personelin şifresi tanımlanmamış.");
    }

    protected override void SilmeKontrolu(int id)
    {
        AktifKullanici.YoneticiKontrol();
        if (AktifKullanici.Personel?.Id == id)
            throw new IsKuraliException("Kendi hesabınızı silemezsiniz.");
    }
}