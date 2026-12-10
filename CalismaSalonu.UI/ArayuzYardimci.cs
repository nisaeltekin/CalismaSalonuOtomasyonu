using DevExpress.Utils;
using DevExpress.XtraEditors;

namespace CalismaSalonu.UI;

/// <summary>Diyalog pencerelerinde tekrar eden ayarlar tek yerde.</summary>
public static class ArayuzYardimci
{
    public static void DialogAyarla(Form form, string baslik, int genislik, int yukseklik)
    {
        form.Text = baslik;
        form.FormBorderStyle = FormBorderStyle.FixedDialog;
        form.MaximizeBox = false;
        form.MinimizeBox = false;
        form.StartPosition = FormStartPosition.CenterParent;
        form.ClientSize = new Size(genislik, yukseklik);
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
}