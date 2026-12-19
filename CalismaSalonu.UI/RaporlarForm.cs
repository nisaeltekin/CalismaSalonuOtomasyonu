using CalismaSalonu.Business;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;

namespace CalismaSalonu.UI;

/// <summary>Tarih aralığına göre özet gelir raporları (sekmeli).</summary>
public class RaporlarForm : XtraForm, IYenilenebilirForm
{
    private readonly RaporService _raporService = new();
    private readonly DateEdit dtBaslangic = new() { Width = 130 };
    private readonly DateEdit dtBitis = new() { Width = 130 };
    private readonly XtraTabControl sekmeler = new() { Dock = DockStyle.Fill };
    private readonly GridControl gridGunluk = GridOlustur();
    private readonly GridControl gridYontem = GridOlustur();
    private readonly GridControl gridKalem = GridOlustur();

    public RaporlarForm()
    {
        Text = "Raporlar";

        sekmeler.TabPages.Add(Sekme("Günlük Gelir", gridGunluk));
        sekmeler.TabPages.Add(Sekme("Ödeme Yöntemleri", gridYontem));
        sekmeler.TabPages.Add(Sekme("Paket ve Kullanım Gelirleri", gridKalem));

        dtBaslangic.EditValue = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        dtBitis.EditValue = DateTime.Today;
        dtBaslangic.Margin = dtBitis.Margin = new Padding(0, 4, 8, 0);
        dtBaslangic.EditValueChanged += (s, e) => Yenile();
        dtBitis.EditValueChanged += (s, e) => Yenile();

        var arac = new AracPaneli();
        arac.Sol.Controls.AddRange(new Control[]
        {
            Etiket("Tarih aralığı:"), dtBaslangic, Etiket("–"), dtBitis
        });
        arac.SagaEkle(
            ArayuzYardimci.IkonButon(Ikonlar.Excel, "Excel'e aktar", ExcelAktar),
            ArayuzYardimci.IkonButon(Ikonlar.Pdf, "PDF'e aktar",
                () => ArayuzYardimci.PdfAktar(AktifGrid, $"Rapor_{sekmeler.SelectedTabPage.Text}", this)),
            ArayuzYardimci.IkonButon(Ikonlar.Yazdir, "Yazdır (önizleme)", () => AktifGrid.ShowRibbonPrintPreview()),
            ArayuzYardimci.IkonButon(Ikonlar.Yenile, "Yenile (F5)", Yenile));

        Controls.Add(sekmeler);
        Controls.Add(arac);
        Load += (s, e) => Yenile();
    }

    private GridControl AktifGrid => sekmeler.SelectedTabPage.Controls.OfType<GridControl>().First();

    private static GridControl GridOlustur()
    {
        var grid = new GridControl { Dock = DockStyle.Fill };
        var view = new GridView(grid);
        grid.MainView = view;
        ListeGorunumu.Uygula(view);
        view.OptionsBehavior.Editable = false;
        view.OptionsView.ShowGroupPanel = false;
        view.OptionsView.ShowFooter = true;
        view.OptionsView.ShowViewCaption = true;
        view.OptionsSelection.EnableAppearanceFocusedCell = false;
        return grid;
    }

    private static XtraTabPage Sekme(string baslik, GridControl grid)
    {
        var sayfa = new XtraTabPage { Text = baslik };
        sayfa.Controls.Add(grid);
        return sayfa;
    }

    private static LabelControl Etiket(string metin) =>
        new() { Text = metin, Margin = new Padding(8, 9, 6, 0) };

    public void Yenile()
    {
        if (dtBaslangic.EditValue is not DateTime bas || dtBitis.EditValue is not DateTime bit) return;
        var baslangic = bas.Date;
        var bitis = bit.Date.AddDays(1);
        var aralik = $"({bas:dd.MM.yyyy} - {bit:dd.MM.yyyy})";

        Mesaj.Dene(() =>
        {
            Doldur(gridGunluk, _raporService.GunlukGelir(baslangic, bitis), $"Günlük Gelir Raporu  {aralik}");
            TarihBicimi(gridGunluk, nameof(GunlukGelirSatiri.Tarih));
            Toplamlar(gridGunluk, nameof(GunlukGelirSatiri.OdemeSayisi), nameof(GunlukGelirSatiri.Toplam));

            Doldur(gridYontem, _raporService.YontemeGore(baslangic, bitis), $"Ödeme Yöntemlerine Göre Gelir  {aralik}");
            Toplamlar(gridYontem, nameof(YontemSatiri.Adet), nameof(YontemSatiri.Toplam));

            Doldur(gridKalem, _raporService.GelirKalemleri(baslangic, bitis), $"Paket ve Kullanım Gelirleri  {aralik}");
            Toplamlar(gridKalem, nameof(GelirKalemiSatiri.Adet), nameof(GelirKalemiSatiri.Toplam));
        });
    }

    private static void Doldur<T>(GridControl grid, List<T> veri, string baslik)
    {
        grid.DataSource = veri;
        var view = (GridView)grid.MainView;
        view.ViewCaption = baslik;
        view.BestFitColumns();
    }

    private static void TarihBicimi(GridControl grid, string alan)
    {
        if (((GridView)grid.MainView).Columns[alan] is not { } sutun) return;
        sutun.DisplayFormat.FormatType = FormatType.DateTime;
        sutun.DisplayFormat.FormatString = "dd.MM.yyyy dddd";
    }

    /// <summary>Adet sütununa toplam adet, tutar sütununa para biçimi ve genel toplam ekler.</summary>
    private static void Toplamlar(GridControl grid, string adetAlani, string tutarAlani)
    {
        var view = (GridView)grid.MainView;

        if (view.Columns[adetAlani] is { } adet && adet.Summary.Count == 0)
            adet.Summary.Add(SummaryItemType.Sum, adetAlani, "Toplam: {0}");

        if (view.Columns[tutarAlani] is { } tutar)
        {
            tutar.DisplayFormat.FormatType = FormatType.Numeric;
            tutar.DisplayFormat.FormatString = "c2";
            if (tutar.Summary.Count == 0)
                tutar.Summary.Add(SummaryItemType.Sum, tutarAlani, "Toplam: {0:c2}");
        }
    }

    private void ExcelAktar()
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
            FileName = $"Rapor_{sekmeler.SelectedTabPage.Text}_{DateTime.Now:yyyyMMdd}.xlsx"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        if (Mesaj.Dene(() => AktifGrid.ExportToXlsx(dialog.FileName)))
            Mesaj.Bilgi("Rapor Excel'e aktarıldı.");
    }
}