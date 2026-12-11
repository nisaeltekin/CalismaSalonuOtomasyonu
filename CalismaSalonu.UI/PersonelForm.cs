using System.ComponentModel;
using CalismaSalonu.Business;
using DevExpress.Utils;

namespace CalismaSalonu.UI;

public record PersonelSatiri(
    [property: Browsable(false)] int Id,
    [property: DisplayName("Ad Soyad")] string AdSoyad,
    [property: DisplayName("Kullanıcı Adı")] string KullaniciAdi,
    [property: DisplayName("Rol")] string Rol,
    [property: DisplayName("Telefon")] string Telefon,
    [property: DisplayName("E-posta")] string? Eposta,
    [property: DisplayName("Kayıt Tarihi")] DateTime KayitTarihi);

public class PersonelForm : ListeFormu<PersonelSatiri>
{
    private readonly PersonelService _personelService = new();

    public PersonelForm() : base("Personel", "Ad, kullanıcı adı veya telefon ile ara...") { }

    protected override List<PersonelSatiri> SatirlariGetir() =>
        _personelService.Listele()
            .Select(p => new PersonelSatiri(p.Id, p.AdSoyad, p.KullaniciAdi, p.RolAciklamasi,
                                            p.Telefon, p.Eposta, p.OlusturmaTarihi))
            .ToList();

    protected override int SatirId(PersonelSatiri satir) => satir.Id;
    protected override string SatirAdi(PersonelSatiri satir) => satir.AdSoyad;

    protected override bool YeniKayitAc()
    {
        using var form = new PersonelDuzenleForm();
        return form.ShowDialog(this) == DialogResult.OK;
    }

    protected override bool DuzenlemeAc(int id)
    {
        using var form = new PersonelDuzenleForm(id);
        return form.ShowDialog(this) == DialogResult.OK;
    }

    protected override void KayitSil(int id) => _personelService.Sil(id);

    protected override void BicimleriAyarla() =>
        SutunBicimi(nameof(PersonelSatiri.KayitTarihi), FormatType.DateTime, "dd.MM.yyyy");
}