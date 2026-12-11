using CalismaSalonu.Business;
using DevExpress.XtraEditors;

namespace CalismaSalonu.UI;

/// <summary>
/// Yapay zekanın ürettiği bir yorumu gösteren pencere.
/// Yorum pencere açıldıktan sonra arka planda üretilir, bu sırada arayüz donmaz.
/// </summary>
public class AiYorumForm : XtraForm
{
    private readonly MemoEdit memo = new();
    private readonly MarqueeProgressBarControl yukleniyor = new();

    public AiYorumForm(string baslik, Func<Task<string>> yorumUret)
    {
        Text = baslik;
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(780, 560);
        MinimizeBox = false;

        yukleniyor.Dock = DockStyle.Top;
        yukleniyor.Height = 6;

        memo.Dock = DockStyle.Fill;
        memo.Properties.ReadOnly = true;
        memo.Properties.ScrollBars = ScrollBars.Vertical;
        memo.Properties.Appearance.Font = new Font("Segoe UI", 11f);
        memo.Text = "Yapay zeka verileri inceliyor, bu birkaç saniye sürebilir...";

        var btnKapat = ArayuzYardimci.AnaButon("Kapat");
        btnKapat.Click += (s, e) => Close();
        var btnKopyala = new SimpleButton { Text = "Kopyala" };
        btnKopyala.Click += (s, e) =>
        {
            if (!string.IsNullOrWhiteSpace(memo.Text))
                Clipboard.SetText(memo.Text);
        };

        Controls.Add(ArayuzYardimci.AltButonPaneli(btnKapat, btnKopyala));
        Controls.Add(yukleniyor);
        Controls.Add(memo);
        memo.BringToFront();

        Shown += async (s, e) =>
        {
            try
            {
                var yorum = await yorumUret();
                if (!IsDisposed)
                    memo.Text = yorum.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
            }
            catch (IsKuraliException ex)
            {
                if (!IsDisposed) memo.Text = ex.Message;
            }
            catch (Exception ex)
            {
                if (!IsDisposed) memo.Text = "Beklenmeyen bir hata oluştu: " + ex.Message;
            }
            finally
            {
                if (!IsDisposed) yukleniyor.Visible = false;
            }
        };
    }
}