using DevExpress.XtraEditors;

namespace CalismaSalonu.UI;

/// <summary>
/// Program açılırken gösterilen logo ekranı. Bu sırada veritabanı bağlantısı arka planda hazırlanır,
/// böylece giriş ekranı açıldıktan sonra ilk işlem beklemez.
/// </summary>
public class AcilisEkrani : XtraForm
{
    private static readonly Color Zemin = Color.FromArgb(24, 95, 165);
    private readonly LabelControl lblDurum = new();

    public AcilisEkrani()
    {
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        ShowInTaskbar = false;
        TopMost = true;
        ClientSize = new Size(440, 270);
        LookAndFeel.UseDefaultLookAndFeel = false;   // tema rengini değil kendi zeminimizi kullan
        LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
        BackColor = Zemin;

        var logo = new LabelControl
        {
            AutoSizeMode = LabelAutoSizeMode.None,
            Size = new Size(76, 76),
            Location = new Point((440 - 76) / 2, 34)
        };
        logo.ImageOptions.SvgImage = Ikonlar.Logo;
        logo.ImageOptions.SvgImageSize = new Size(76, 76);

        var lblAd = Etiket("Odak", new Font("Segoe UI Semibold", 22f), Color.White, 120);
        var lblAlt = Etiket("Çalışma salonu yönetimi", new Font("Segoe UI", 10f), Color.FromArgb(181, 212, 244), 162);

        var cubuk = new MarqueeProgressBarControl
        {
            Location = new Point(90, 206),
            Size = new Size(260, 8)
        };

        lblDurum.AutoSizeMode = LabelAutoSizeMode.None;
        lblDurum.Size = new Size(440, 20);
        lblDurum.Location = new Point(0, 224);
        lblDurum.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
        lblDurum.Appearance.ForeColor = Color.FromArgb(181, 212, 244);
        lblDurum.Appearance.BackColor = Zemin;
        lblDurum.Text = "Başlatılıyor...";

        Controls.AddRange(new Control[] { logo, lblAd, lblAlt, cubuk, lblDurum });
    }

    private static LabelControl Etiket(string metin, Font font, Color renk, int y)
    {
        var etiket = new LabelControl
        {
            Text = metin,
            AutoSizeMode = LabelAutoSizeMode.None,
            Size = new Size(440, (int)(font.Size * 2)),
            Location = new Point(0, y)
        };
        etiket.Appearance.Font = font;
        etiket.Appearance.ForeColor = renk;
        etiket.Appearance.BackColor = Zemin;
        etiket.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
        return etiket;
    }

    public void Durum(string metin)
    {
        lblDurum.Text = metin;
        lblDurum.Refresh();
    }

    /// <summary>
    /// Açılış ekranını gösterir, verilen işi arka planda çalıştırır (en az 1,2 saniye ekranda kalır).
    /// İş hata verirse ekran kapanır ve hata yukarı fırlatılır.
    /// </summary>
    public static void Calistir(string durum, Action islem)
    {
        using var ekran = new AcilisEkrani();
        ekran.Show();
        ekran.Durum(durum);

        var gorev = Task.Run(islem);
        var enAz = Task.Delay(1200);
        while (!gorev.IsCompleted || !enAz.IsCompleted)
        {
            Application.DoEvents();   // ilerleme çubuğu dönsün
            Thread.Sleep(15);
        }
        ekran.Close();
        gorev.GetAwaiter().GetResult();   // hata olduysa burada fırlatılır
    }
}
