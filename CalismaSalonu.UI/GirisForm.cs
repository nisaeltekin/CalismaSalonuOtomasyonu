using CalismaSalonu.Business;
using DevExpress.XtraEditors;

namespace CalismaSalonu.UI;

public class GirisForm : XtraForm
{
    private readonly TextEdit txtKullaniciAdi = new();
    private readonly TextEdit txtSifre = new();
    private readonly SimpleButton btnGiris = new();
    private readonly PersonelService _personelService = new();

    public GirisForm()
    {
        Text = "Çalışma Salonu Otomasyonu";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(400, 290);

        var lblBaslik = new LabelControl { Text = "Çalışma Salonu", Location = new Point(40, 30) };
        lblBaslik.Appearance.Font = new Font("Segoe UI Semibold", 20f);

        var lblAlt = new LabelControl { Text = "Devam etmek için giriş yapın", Location = new Point(42, 75) };
        lblAlt.Appearance.ForeColor = Color.Gray;

        txtKullaniciAdi.Location = new Point(40, 115);
        txtKullaniciAdi.Size = new Size(320, 32);
        txtKullaniciAdi.Properties.NullValuePrompt = "Kullanıcı adı";
        txtKullaniciAdi.Properties.NullValuePromptShowForEmptyValue = true;

        txtSifre.Location = new Point(40, 160);
        txtSifre.Size = new Size(320, 32);
        txtSifre.Properties.UseSystemPasswordChar = true;
        txtSifre.Properties.NullValuePrompt = "Şifre";
        txtSifre.Properties.NullValuePromptShowForEmptyValue = true;

        btnGiris.Text = "Giriş Yap";
        btnGiris.Location = new Point(40, 215);
        btnGiris.Size = new Size(320, 40);
        btnGiris.Appearance.Font = new Font("Segoe UI Semibold", 10f);
        btnGiris.Click += BtnGiris_Click;

        AcceptButton = btnGiris; // Enter tuşu ile giriş
        Controls.AddRange(new Control[] { lblBaslik, lblAlt, txtKullaniciAdi, txtSifre, btnGiris });
    }

    private void BtnGiris_Click(object? sender, EventArgs e)
    {
        bool basarili = Mesaj.Dene(() => _personelService.GirisYap(txtKullaniciAdi.Text, txtSifre.Text));

        if (basarili)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
        else
        {
            txtSifre.Text = string.Empty;
            txtSifre.Focus();
        }
    }
}