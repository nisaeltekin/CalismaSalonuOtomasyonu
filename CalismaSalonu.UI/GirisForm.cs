using CalismaSalonu.Business;
using DevExpress.XtraEditors;

namespace CalismaSalonu.UI;

/// <summary>Personel giriş ekranı: solda Odak logolu mavi şerit, sağda giriş formu.</summary>
public class GirisForm : XtraForm
{
    private static readonly Color Mavi = Color.FromArgb(47, 109, 181);
    private static readonly Color AcikMavi = Color.FromArgb(181, 212, 244);

    private readonly TextEdit txtKullaniciAdi = new();
    private readonly TextEdit txtSifre = new();
    private readonly SimpleButton btnGiris = new();
    private readonly PersonelService _personelService = new();

    public GirisForm()
    {
        Text = "Odak";
        IconOptions.SvgImage = Ikonlar.Logo;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(640, 360);

        Controls.Add(SolSerit());
        SagFormuOlustur();
    }

    /// <summary>Logo, uygulama adı ve kısa tanıtım.</summary>
    private static Panel SolSerit()
    {
        var panel = new Panel { Dock = DockStyle.Left, Width = 240, BackColor = Mavi };

        var logo = new LabelControl
        {
            AutoSizeMode = LabelAutoSizeMode.None,
            Size = new Size(64, 64),
            Location = new Point(28, 36)
        };
        logo.ImageOptions.SvgImage = Ikonlar.Logo;
        logo.ImageOptions.SvgImageSize = new Size(64, 64);

        var lblAd = Etiket("Odak", new Font("Segoe UI Semibold", 22f), Color.White, new Point(26, 112));
        var lblAlt = Etiket("Çalışma salonu yönetimi", new Font("Segoe UI", 10f), AcikMavi, new Point(28, 158));
        var lblAlt2 = Etiket("250 masa · 2 salon\nYapay zeka destekli", new Font("Segoe UI", 9f), AcikMavi, new Point(28, 300));

        panel.Controls.AddRange(new Control[] { logo, lblAd, lblAlt, lblAlt2 });
        return panel;
    }

    private static LabelControl Etiket(string metin, Font font, Color renk, Point konum)
    {
        var etiket = new LabelControl { Text = metin, Location = konum };
        etiket.Appearance.Font = font;
        etiket.Appearance.ForeColor = renk;
        etiket.Appearance.BackColor = Mavi;
        return etiket;
    }

    private void SagFormuOlustur()
    {
        const int x = 290, genislik = 300;

        var lblBaslik = new LabelControl { Text = "Hoş geldiniz", Location = new Point(x, 48) };
        lblBaslik.Appearance.Font = new Font("Segoe UI Semibold", 18f);

        var lblAlt = new LabelControl { Text = "Devam etmek için giriş yapın", Location = new Point(x + 2, 90) };
        lblAlt.Appearance.ForeColor = Color.Gray;

        txtKullaniciAdi.Location = new Point(x, 130);
        txtKullaniciAdi.Size = new Size(genislik, 34);
        txtKullaniciAdi.Properties.NullValuePrompt = "Kullanıcı adı";
        txtKullaniciAdi.Properties.NullValuePromptShowForEmptyValue = true;

        txtSifre.Location = new Point(x, 176);
        txtSifre.Size = new Size(genislik, 34);
        txtSifre.Properties.UseSystemPasswordChar = true;
        txtSifre.Properties.NullValuePrompt = "Şifre";
        txtSifre.Properties.NullValuePromptShowForEmptyValue = true;

        btnGiris.Text = "Giriş Yap";
        btnGiris.Location = new Point(x, 232);
        btnGiris.Size = new Size(genislik, 42);
        btnGiris.Appearance.Font = new Font("Segoe UI Semibold", 10.5f);
        btnGiris.Appearance.BackColor = Mavi;
        btnGiris.Appearance.ForeColor = Color.White;
        btnGiris.Appearance.Options.UseBackColor = true;
        btnGiris.Appearance.Options.UseForeColor = true;
        btnGiris.Click += BtnGiris_Click;

        var lblSurum = new LabelControl { Text = "Sürüm 1.0", Location = new Point(x + genislik - 56, 326) };
        lblSurum.Appearance.ForeColor = Color.Silver;

        AcceptButton = btnGiris; // Enter tuşu ile giriş
        Controls.AddRange(new Control[] { lblBaslik, lblAlt, txtKullaniciAdi, txtSifre, btnGiris, lblSurum });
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
