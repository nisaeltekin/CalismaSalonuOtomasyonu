using System.ComponentModel;
using CalismaSalonu.Business;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace CalismaSalonu.UI;

public record BitecekAbonelikSatiri(
    [property: DisplayName("Üye")] string Uye,
    [property: DisplayName("Telefon")] string Telefon,
    [property: DisplayName("Paket")] string Paket,
    [property: DisplayName("Bitiş")] DateTime Bitis,
    [property: DisplayName("Kalan Süre")] string Kalan);

/// <summary>Salonun anlık durumunu özetleyen genel bakış ekranı.</summary>
public class DashboardForm : XtraForm, IYenilenebilirForm
{
    private readonly IstatistikService _istatistikService = new();

    private readonly OzetKutusu kutuDoluluk = new("Doluluk", Color.FromArgb(55, 138, 221));
    private readonly OzetKutusu kutuSalonda = new("Salondaki kişi", Color.FromArgb(29, 158, 117));
    private readonly OzetKutusu kutuAbone = new("Aktif abone", Color.FromArgb(127, 119, 221));
    private readonly OzetKutusu kutuBugun = new("Bugünkü gelir", Color.FromArgb(239, 159, 39));
    private readonly OzetKutusu kutuAy = new("Bu ayki gelir", Color.FromArgb(216, 90, 48));
    private readonly OzetKutusu kutuRezervasyon = new("Bekleyen rezervasyon", Color.FromArgb(212, 83, 126));

    private readonly ChartControl grafikGelir = new() { Dock = DockStyle.Fill };
    private readonly ChartControl grafikYogunluk = new() { Dock = DockStyle.Fill };
    private readonly GridControl gridBitecek = new() { Dock = DockStyle.Fill };
    private readonly GridView gridViewBitecek;
    private readonly LabelControl lblGuncelleme = new();
    private readonly System.Windows.Forms.Timer yenilemeTimer = new() { Interval = 60_000 };

    public DashboardForm()
    {
        Text = "Dashboard";

        gridViewBitecek = new GridView(gridBitecek);
        gridBitecek.MainView = gridViewBitecek;
        ListeGorunumu.Uygula(gridViewBitecek);
        gridViewBitecek.OptionsBehavior.Editable = false;
        gridViewBitecek.OptionsView.ShowGroupPanel = false;
        gridViewBitecek.OptionsView.ShowViewCaption = true;
        gridViewBitecek.ViewCaption = "Paketi 3 gün içinde bitecek üyeler";
        gridViewBitecek.OptionsSelection.EnableAppearanceFocusedCell = false;

        var btnYenile = ArayuzYardimci.IkonButon(Ikonlar.Yenile, "Yenile (F5)", Yenile);
        btnYenile.Margin = new Padding(0, 33, 12, 0);
        var btnAiYorum = ArayuzYardimci.AnaButon("Yapay zeka ile yorumla");
        btnAiYorum.ImageOptions.SvgImage = Ikonlar.Asistan;
        btnAiYorum.ImageOptions.SvgImageSize = new Size(18, 18);
        btnAiYorum.Size = new Size(210, 34);
        btnAiYorum.Margin = new Padding(0, 33, 12, 0);
        btnAiYorum.Click += (s, e) =>
        {
            using var form = new AiYorumForm("Dashboard yorumu",
                () => new SalonAsistani(new OllamaServisi()).DashboardYorumlaAsync());
            form.ShowDialog(this);
        };
        lblGuncelleme.Margin = new Padding(0, 42, 0, 0);
        lblGuncelleme.Appearance.ForeColor = Color.Gray;

        var kutular = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12, 12, 12, 0),
            BackColor = Color.Transparent,
            WrapContents = false
        };
        kutular.Controls.AddRange(new Control[]
        {
            kutuDoluluk, kutuSalonda, kutuAbone, kutuBugun, kutuAy, kutuRezervasyon,
            btnAiYorum, btnYenile, lblGuncelleme
        });

        // Yerleşim: üstte kutular, ortada iki grafik yan yana, altta liste
        var tablo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3 };
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 124));
        tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 45));

        tablo.Controls.Add(kutular, 0, 0);
        tablo.SetColumnSpan(kutular, 2);
        tablo.Controls.Add(grafikGelir, 0, 1);
        tablo.Controls.Add(grafikYogunluk, 1, 1);
        tablo.Controls.Add(gridBitecek, 0, 2);
        tablo.SetColumnSpan(gridBitecek, 2);

        Controls.Add(tablo);

        Load += (s, e) => Yenile();
        yenilemeTimer.Tick += (s, e) => Yenile();
        yenilemeTimer.Start();
        FormClosed += (s, e) => yenilemeTimer.Dispose();
    }

    public void Yenile()
    {
        Mesaj.Dene(() =>
        {
            var ozet = _istatistikService.Ozet();

            kutuDoluluk.Ayarla($"%{ozet.DolulukOrani:0}", $"{ozet.DoluMasa} / {ozet.ToplamMasa} masa dolu");
            kutuSalonda.Ayarla(ozet.DoluMasa.ToString(), $"Bugün toplam {ozet.BugunkuOturumSayisi} giriş");
            kutuAbone.Ayarla(ozet.AktifAboneSayisi.ToString(), "Geçerli paketi olan üye");
            kutuBugun.Ayarla($"{ozet.BugunkuGelir:c0}", DateTime.Today.ToString("dd MMMM dddd"));
            kutuAy.Ayarla($"{ozet.BuAykiGelir:c0}", DateTime.Today.ToString("MMMM yyyy"));
            kutuRezervasyon.Ayarla(ozet.BekleyenRezervasyon.ToString(), "Henüz başlamamış / devam eden");

            GelirGrafiginiCiz();
            YogunlukGrafiginiCiz();

            gridBitecek.DataSource = ozet.BitmekUzereOlanlar
                .Select(a => new BitecekAbonelikSatiri(
                    a.Uye.AdSoyad, a.Uye.Telefon, a.Paket.Ad,
                    a.BitisTarihi!.Value, KalanMetni(a.BitisTarihi.Value)))
                .ToList();

            if (gridViewBitecek.Columns[nameof(BitecekAbonelikSatiri.Bitis)] is { } bitis)
            {
                bitis.DisplayFormat.FormatType = FormatType.DateTime;
                bitis.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            }
            gridViewBitecek.BestFitColumns();

            lblGuncelleme.Text = $"Son güncelleme: {DateTime.Now:HH:mm:ss}";
        });
    }

    private static string KalanMetni(DateTime bitis)
    {
        var kalan = bitis - DateTime.Now;
        return kalan.TotalHours < 24
            ? $"{Math.Max(0, (int)kalan.TotalHours)} saat"
            : $"{(int)kalan.TotalDays} gün";
    }

    private void GelirGrafiginiCiz()
    {
        var seri = new Series("Gelir", ViewType.Bar)
        {
            ArgumentScaleType = ScaleType.Qualitative,
            LabelsVisibility = DefaultBoolean.True
        };
        seri.Label.TextPattern = "{V:c0}";

        foreach (var (gun, tutar) in _istatistikService.GunlukGelir(7))
            seri.Points.Add(new SeriesPoint(gun.ToString("dd.MM ddd"), (double)tutar));

        GrafigiYenile(grafikGelir, seri, "Son 7 Günün Geliri");
    }

    private void YogunlukGrafiginiCiz()
    {
        var seri = new Series("Giriş sayısı", ViewType.SplineArea)
        {
            ArgumentScaleType = ScaleType.Qualitative
        };

        foreach (var (saat, adet) in _istatistikService.SaatlikYogunluk(7).Where(k => k.Key is >= 7 and <= 23))
            seri.Points.Add(new SeriesPoint($"{saat:00}:00", (double)adet));

        GrafigiYenile(grafikYogunluk, seri, "Saatlere Göre Yoğunluk (son 7 gün, giriş sayısı)");
    }

    private static void GrafigiYenile(ChartControl grafik, Series seri, string baslik)
    {
        grafik.Series.Clear();
        grafik.Series.Add(seri);
        grafik.Legend.Visibility = DefaultBoolean.False;
        if (grafik.Titles.Count == 0)
            grafik.Titles.Add(new ChartTitle { Text = baslik });
    }
}