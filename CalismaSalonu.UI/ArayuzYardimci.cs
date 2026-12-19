using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;

namespace CalismaSalonu.UI;

/// <summary>Diyalog pencerelerinde tekrar eden ayarlar tek yerde.</summary>
public static class ArayuzYardimci
{
    /// <summary>Listeyi PDF dosyasına aktarır ve isterse dosyayı açar.</summary>
    public static void PdfAktar(DevExpress.XtraGrid.GridControl grid, string dosyaAdi, IWin32Window? sahip = null)
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "PDF Dosyası (*.pdf)|*.pdf",
            FileName = $"{dosyaAdi}_{DateTime.Now:yyyyMMdd}.pdf"
        };
        if (dialog.ShowDialog(sahip) != DialogResult.OK) return;

        if (Mesaj.Dene(() => grid.ExportToPdf(dialog.FileName))
            && Mesaj.Onay("PDF dosyası oluşturuldu. Şimdi açmak ister misiniz?"))
        {
            Mesaj.Dene(() => System.Diagnostics.Process.Start(
                new System.Diagnostics.ProcessStartInfo(dialog.FileName) { UseShellExecute = true }));
        }
    }

    public static void DialogAyarla(Form form, string baslik, int genislik, int yukseklik)
    {
        form.Text = baslik;
        form.FormBorderStyle = FormBorderStyle.FixedDialog;
        form.MaximizeBox = false;
        form.MinimizeBox = false;
        form.StartPosition = FormStartPosition.CenterParent;
        form.ClientSize = new Size(genislik, yukseklik);
        if (form is XtraForm xtra)
            xtra.IconOptions.SvgImage = Ikonlar.Logo;
    }

    /// <summary>Alt kısımda sağa yaslı buton paneli. İlk verilen buton en sağda durur.</summary>
    public static FlowLayoutPanel AltButonPaneli(params SimpleButton[] butonlar)
    {
        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 60,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(12, 12, 12, 0),
            BackColor = Color.Transparent
        };
        foreach (var buton in butonlar)
        {
            buton.Size = new Size(130, 36);
            buton.Margin = new Padding(8, 0, 0, 0);
            panel.Controls.Add(buton);
        }
        return panel;
    }

    /// <summary>Kalın yazılı ana işlem butonu (Kaydet, Giriş Yap vb.).</summary>
    public static SimpleButton AnaButon(string metin)
    {
        var buton = new SimpleButton { Text = metin };
        buton.Appearance.Font = new Font(AppearanceObject.DefaultFont, FontStyle.Bold);
        return buton;
    }

    /// <summary>Sadece ikondan oluşan kare buton; fareyle üzerine gelince ipucu gösterir.</summary>
    public static SimpleButton IkonButon(SvgImage ikon, string ipucu, Action islem)
    {
        var b = new SimpleButton
        {
            Size = new Size(36, 34),
            Margin = new Padding(6, 0, 0, 0),
            ToolTip = ipucu,
            PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light
        };
        b.ImageOptions.SvgImage = ikon;
        b.ImageOptions.SvgImageSize = new Size(20, 20);
        b.ImageOptions.Location = ImageLocation.MiddleCenter;
        b.Click += (s, e) => islem();
        return b;
    }

    /// <summary>İkonlu ve yazılı buton (Yeni Üye, Yeni Rezervasyon gibi ana işlemler için).</summary>
    public static SimpleButton MetinliButon(string metin, SvgImage ikon, Action islem, int genislik = 130, string? ipucu = null)
    {
        var b = new SimpleButton { Text = metin, Size = new Size(genislik, 34), Margin = new Padding(0, 0, 8, 0), ToolTip = ipucu };
        b.ImageOptions.SvgImage = ikon;
        b.ImageOptions.SvgImageSize = new Size(18, 18);
        b.Click += (s, e) => islem();
        return b;
    }
}

/// <summary>
/// Ekranların üstündeki araç çubuğu: soldaki alan ana işlemler ve filtreler için,
/// sağdaki alan yenile / Excel / yazdır gibi ikon butonları için.
/// </summary>
public class AracPaneli : Panel
{
    public FlowLayoutPanel Sol { get; } = new()
    {
        Dock = DockStyle.Fill,
        WrapContents = false,
        BackColor = Color.Transparent
    };

    public FlowLayoutPanel Sag { get; } = new()
    {
        Dock = DockStyle.Right,
        AutoSize = true,
        AutoSizeMode = AutoSizeMode.GrowAndShrink,
        FlowDirection = FlowDirection.RightToLeft,
        WrapContents = false,
        BackColor = Color.Transparent
    };

    public AracPaneli()
    {
        Dock = DockStyle.Top;
        Height = 52;
        Padding = new Padding(8, 8, 8, 0);
        BackColor = Color.Transparent;
        Controls.Add(Sol);
        Controls.Add(Sag);
        Sol.BringToFront();   // Fill en son yerleşsin
    }

    /// <summary>Sağ tarafa ikon butonları ekler. Verilen sırayla soldan sağa dizilir.</summary>
    public void SagaEkle(params Control[] kontroller)
    {
        foreach (var k in Enumerable.Reverse(kontroller))
            Sag.Controls.Add(k);
    }
}
