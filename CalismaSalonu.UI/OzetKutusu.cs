using DevExpress.XtraEditors;

namespace CalismaSalonu.UI;

/// <summary>Dashboard'daki sayı kutucuğu: başlık, büyük değer ve alt açıklama.</summary>
public class OzetKutusu : PanelControl
{
    private readonly LabelControl _baslik = new();
    private readonly LabelControl _deger = new();
    private readonly LabelControl _alt = new();

    public OzetKutusu(string baslik, Color vurguRengi)
    {
        Size = new Size(240, 100);
        Margin = new Padding(0, 0, 12, 0);

        var serit = new Panel { Dock = DockStyle.Left, Width = 6, BackColor = vurguRengi };

        _baslik.Text = baslik;
        _baslik.Location = new Point(20, 10);
        _baslik.Appearance.Font = new Font("Segoe UI", 9.5f);
        _baslik.Appearance.ForeColor = Color.DimGray;

        _deger.Text = "-";
        _deger.Location = new Point(20, 32);
        _deger.Appearance.Font = new Font("Segoe UI Semibold", 20f);

        _alt.Location = new Point(20, 72);
        _alt.Appearance.Font = new Font("Segoe UI", 8.5f);
        _alt.Appearance.ForeColor = Color.Gray;

        Controls.AddRange(new Control[] { serit, _baslik, _deger, _alt });
    }

    public void Ayarla(string deger, string? altAciklama = null)
    {
        _deger.Text = deger;
        _alt.Text = altAciklama ?? string.Empty;
    }
}