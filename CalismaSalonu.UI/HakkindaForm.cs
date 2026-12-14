using System.Diagnostics;
using DevExpress.XtraEditors;

namespace CalismaSalonu.UI;

/// <summary>Uygulama hakkında bilgi penceresi.</summary>
public class HakkindaForm : XtraForm
{
    private const string RepoAdresi = "https://github.com/nisaeltekin/CalismaSalonuOtomasyonu";

    public HakkindaForm()
    {
        ArayuzYardimci.DialogAyarla(this, "Hakkında", 520, 330);

        var logo = new LabelControl
        {
            AutoSizeMode = LabelAutoSizeMode.None,
            Size = new Size(64, 64),
            Location = new Point(24, 22)
        };
        logo.ImageOptions.SvgImage = Ikonlar.Logo;
        logo.ImageOptions.SvgImageSize = new Size(64, 64);

        var lblAd = new LabelControl { Text = "Odak", Location = new Point(102, 26) };
        lblAd.Appearance.Font = new Font("Segoe UI Semibold", 20f);

        var lblAlt = new LabelControl { Text = "Çalışma salonu yönetimi  ·  Sürüm 1.0", Location = new Point(104, 66) };
        lblAlt.Appearance.ForeColor = Color.Gray;

        var bilgiler = new (string Baslik, string Deger)[]
        {
            ("Geliştiren", "Nisanur Eltekin"),
            ("Ders", "Nesne Tabanlı Programlama"),
            ("Teknolojiler", "C#, .NET 10, WinForms, DevExpress, EF Core, SQL Server, Ollama"),
            ("Mimari", "Entities → DataAccess → Business → UI")
        };

        int y = 112;
        var kontroller = new List<Control> { logo, lblAd, lblAlt };
        foreach (var (baslik, deger) in bilgiler)
        {
            var lblBaslik = new LabelControl { Text = baslik, Location = new Point(24, y) };
            lblBaslik.Appearance.ForeColor = Color.Gray;
            kontroller.Add(lblBaslik);
            kontroller.Add(new LabelControl { Text = deger, Location = new Point(130, y) });
            y += 26;
        }

        var lblKaynak = new LabelControl { Text = "Kaynak kod", Location = new Point(24, y) };
        lblKaynak.Appearance.ForeColor = Color.Gray;
        var lnkRepo = new HyperlinkLabelControl { Text = "github.com/nisaeltekin/CalismaSalonuOtomasyonu", Location = new Point(130, y) };
        lnkRepo.Click += (s, e) => Process.Start(new ProcessStartInfo(RepoAdresi) { UseShellExecute = true });
        kontroller.Add(lblKaynak);
        kontroller.Add(lnkRepo);

        var btnKapat = ArayuzYardimci.AnaButon("Kapat");
        btnKapat.DialogResult = DialogResult.OK;
        AcceptButton = btnKapat;
        CancelButton = btnKapat;

        Controls.AddRange(kontroller.ToArray());
        Controls.Add(ArayuzYardimci.AltButonPaneli(btnKapat));
    }
}
