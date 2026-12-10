using System.Drawing.Drawing2D;
using System.Drawing.Text;
using CalismaSalonu.Entities;
using DevExpress.XtraEditors;

namespace CalismaSalonu.UI;

/// <summary>
/// Salon planını çizen kullanıcı kontrolü (DevExpress XtraUserControl'den türetilmiş).
/// Planı pencere boyutuna göre otomatik ölçekler, masaya tıklanınca olay (event) fırlatır.
/// </summary>
public class SalonPlaniKontrolu : XtraUserControl
{
    private readonly List<CizimOgesi> _ogeler = new();
    private readonly List<MasaOgesi> _masalar = new();
    private readonly ToolTip _ipucu = new() { InitialDelay = 200, ReshowDelay = 100 };
    private PlanDonusumu _donusum = new(1, 1, 0, 0);
    private MasaOgesi? _uzerindeki;

    /// <summary>Bir masaya tıklandığında tetiklenir.</summary>
    public event EventHandler<MasaOgesi>? MasaTiklandi;

    public SalonPlaniKontrolu()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    public void Yukle(IEnumerable<PlanOgesi> planOgeleri, IEnumerable<MasaOgesi> masalar)
    {
        _ogeler.Clear();
        _masalar.Clear();

        _ogeler.AddRange(planOgeleri.Select(CizimOgesi.Olustur));
        _masalar.AddRange(masalar);
        _ogeler.AddRange(_masalar);
        _ogeler.Sort((a, b) => a.Katman.CompareTo(b.Katman));

        _uzerindeki = null;
        Invalidate();
    }

    /// <summary>Tüm öğeleri kapsayan alanı bulur ve kontrole sığacak ölçeği hesaplar.</summary>
    /// <summary>
    /// Tüm öğeleri kapsayan alanı bulur ve planı kontrolün tamamını kaplayacak şekilde
    /// yatay ve dikey olarak ayrı ayrı ölçekler.
    /// </summary>
    /// <summary>
    /// Salonun dış çerçevesini (zemin, duvar, pencere) bulur ve planı,
    /// bu çerçeve kontrolün kenarlarına tam oturacak şekilde ölçekler.
    /// </summary>
    private void DonusumuHesapla()
    {
        var yapi = _ogeler.Where(o => o.YapiOgesi).ToList();
        if (yapi.Count == 0 || Width <= 0 || Height <= 0) return;

        var sinir = yapi.Select(o => o.Sinirlar).Aggregate(RectangleF.Union);

        float olcekX = Width / sinir.Width;
        float olcekY = Height / sinir.Height;

        _donusum = new PlanDonusumu(olcekX, olcekY, -sinir.X * olcekX, -sinir.Y * olcekY);
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        DonusumuHesapla();

        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        foreach (var oge in _ogeler)
            oge.Ciz(g, _donusum);   // çok biçimli çağrı: her öğe kendini çizer
    }

    private MasaOgesi? MasaBul(Point ekranNoktasi)
    {
        var planNoktasi = _donusum.PlanNoktasi(ekranNoktasi);
        return _masalar.FirstOrDefault(m => m.IcerirMi(planNoktasi));
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        var masa = MasaBul(e.Location);
        if (masa == _uzerindeki) return;

        if (_uzerindeki is not null)
            _uzerindeki.Vurgulu = false;

        _uzerindeki = masa;
        Cursor = masa is null ? Cursors.Default : Cursors.Hand;

        if (masa is null)
        {
            _ipucu.Hide(this);
        }
        else
        {
            masa.Vurgulu = true;
            _ipucu.Show(masa.IpucuMetni(), this, e.X + 16, e.Y + 16);
        }
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (_uzerindeki is not null)
        {
            _uzerindeki.Vurgulu = false;
            _uzerindeki = null;
            Invalidate();
        }
        _ipucu.Hide(this);
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (e.Button != MouseButtons.Left) return;

        if (MasaBul(e.Location) is { } masa)
        {
            _ipucu.Hide(this);
            MasaTiklandi?.Invoke(this, masa);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _ipucu.Dispose();
        base.Dispose(disposing);
    }
}