using CalismaSalonu.Business;
using CalismaSalonu.Entities;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;

namespace CalismaSalonu.UI;

public class PersonelDuzenleForm : XtraForm
{
    private readonly PersonelService _personelService = new();
    private readonly Personel? _personel;   // düzenlemede dolu, yeni kayıtta null

    private readonly TextEdit txtAd = new();
    private readonly TextEdit txtSoyad = new();
    private readonly TextEdit txtTelefon = new();
    private readonly TextEdit txtEposta = new();
    private readonly TextEdit txtKullaniciAdi = new();
    private readonly RadioGroup rdRol = new();
    private readonly TextEdit txtSifre = new();
    private readonly TextEdit txtSifreTekrar = new();
    private readonly SimpleButton btnKaydet = ArayuzYardimci.AnaButon("Kaydet");
    private readonly SimpleButton btnIptal = new() { Text = "İptal" };

    public PersonelDuzenleForm(int? personelId = null)
    {
        if (personelId is int id)
            _personel = _personelService.Getir(id);

        ArayuzYardimci.DialogAyarla(this, _personel is null ? "Yeni Personel" : "Personel Düzenle", 480, 460);

        rdRol.Properties.Items.AddRange(new[]
        {
            new RadioGroupItem(PersonelRol.Gorevli, "Görevli"),
            new RadioGroupItem(PersonelRol.Yonetici, "Yönetici")
        });
        rdRol.Properties.Columns = 2;
        rdRol.EditValue = PersonelRol.Gorevli;

        txtTelefon.Properties.MaxLength = 15;
        foreach (var kutu in new[] { txtSifre, txtSifreTekrar })
        {
            kutu.Properties.UseSystemPasswordChar = true;
            kutu.Properties.NullValuePromptShowForEmptyValue = true;
            kutu.Properties.NullValuePrompt = _personel is null
                ? "En az 6 karakter"
                : "Değiştirmeyecekseniz boş bırakın";
        }

        var layout = new LayoutControl { Dock = DockStyle.Fill };
        layout.AddItem("Ad *", txtAd);
        layout.AddItem("Soyad *", txtSoyad);
        layout.AddItem("Telefon *", txtTelefon);
        layout.AddItem("E-posta", txtEposta);
        layout.AddItem("Kullanıcı adı *", txtKullaniciAdi);
        var rolItem = layout.AddItem("Rol", rdRol);
        rolItem.SizeConstraintsType = SizeConstraintsType.Custom;
        rolItem.MinSize = new Size(150, 36);
        rolItem.MaxSize = new Size(0, 36);
        layout.AddItem(_personel is null ? "Şifre *" : "Yeni şifre", txtSifre);
        layout.AddItem("Şifre tekrar", txtSifreTekrar);

        Controls.Add(layout);
        Controls.Add(ArayuzYardimci.AltButonPaneli(btnIptal, btnKaydet));

        btnKaydet.Click += (s, e) => Kaydet();
        btnIptal.DialogResult = DialogResult.Cancel;
        CancelButton = btnIptal;
        AcceptButton = btnKaydet;   // Enter ile kaydet

        if (_personel is not null)
            Doldur(_personel);
    }

    private void Doldur(Personel p)
    {
        txtAd.Text = p.Ad;
        txtSoyad.Text = p.Soyad;
        txtTelefon.Text = p.Telefon;
        txtEposta.Text = p.Eposta;
        txtKullaniciAdi.Text = p.KullaniciAdi;
        rdRol.EditValue = p.Rol;
    }

    private void Kaydet()
    {
        bool basarili = Mesaj.Dene(() =>
        {
            var p = _personel ?? new Personel();
            var yeniRol = (PersonelRol)rdRol.EditValue;

            if (_personel is not null && _personel.Id == AktifKullanici.Personel?.Id && yeniRol != PersonelRol.Yonetici)
                throw new IsKuraliException("Kendi yönetici yetkinizi kaldıramazsınız.");

            if (txtSifre.Text != txtSifreTekrar.Text)
                throw new IsKuraliException("Girilen şifreler birbiriyle aynı değil.");

            p.Ad = txtAd.Text;
            p.Soyad = txtSoyad.Text;
            p.Telefon = txtTelefon.Text;
            p.Eposta = txtEposta.Text;
            p.KullaniciAdi = txtKullaniciAdi.Text;
            p.Rol = yeniRol;

            if (_personel is null)
            {
                _personelService.Ekle(p, txtSifre.Text);
            }
            else
            {
                if (!string.IsNullOrEmpty(txtSifre.Text))
                    p.SifreHash = SifreHelper.HashOlustur(txtSifre.Text);
                _personelService.Guncelle(p);
            }
        });

        if (basarili)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}