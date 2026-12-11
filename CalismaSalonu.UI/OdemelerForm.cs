using System.ComponentModel;
using CalismaSalonu.Business;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace CalismaSalonu.UI;

public record OdemeSatiri(
    [property: Browsable(false)] int Id,
    [property: DisplayName("Tarih")] DateTime Tarih,
    [property: DisplayName("Üye")] string Uye,
    [property: DisplayName("Tutar")] decimal Tutar,
    [property: DisplayName("Ödeme Yöntemi")] string Yontem,
    [property: DisplayName("Açıklama")] string? Aciklama,
    [property: DisplayName("Alan Personel")] string Personel);

public class OdemelerForm : XtraForm, IYenilenebilirForm
{
    private readonly RaporService _raporService = new();
    private readonly GridControl grid = new() { Dock = DockStyle.Fill };
    private readonly GridView gridView;
    private readonly DateEdit dtBaslangic = new() { Width = 130 };
    private readonly DateEdit dtBitis = new() { Width = 130 };
    private readonly LabelControl lblOzet = new();
    private bool _ozetlerEklendi;

    public OdemelerForm()
    {
        Text = "Ödemeler";

        gridView = new GridView(grid);
        grid.MainView = gridView;
        gridView.OptionsBehavior.Editable = false;
        gridView.OptionsView.ShowGroupPanel = true;     // sütun sürükleyerek gruplama
        gridView.GroupPanelText = "Gruplamak istediğiniz sütun başlığını buraya sürükleyin";
        gridView.OptionsView.ShowFooter = true;
        gridView.OptionsView.ShowViewCaption = true;    // yazdırırken başlık olur
        gridView.OptionsSelection.EnableAppearanceFocusedCell = false;
        gridView.OptionsFind.AlwaysVisible = true;
        gridView.OptionsFind.FindNullPrompt = "Üye adı veya açıklama ile ara...";
        gridView.OptionsFind.ShowFindButton = false;
        gridView.OptionsFind.ShowClearButton = false;
        gridView.OptionsFind.FindMode = FindMode.Always;

        // Varsayılan: bu ayın başından bugüne
        dtBaslangic.EditValue = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        dtBitis.EditValue = DateTime.Today;
        dtBaslangic.Margin = dtBitis.Margin = new Padding(0, 4, 8, 0);
        dtBaslangic.EditValueChanged += (s, e) => Yenile();
        dtBitis.EditValueChanged += (s, e) => Yenile();

        lblOzet.Appearance.Font = new Font("Segoe UI Semibold", 9.5f);
        lblOzet.Margin = new Padding(16, 9, 0, 0);

        var arac = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 52,
            Padding = new Padding(8, 8, 8, 0),
            BackColor = Color.Transparent,
            WrapContents = false
        };
        arac.Controls.AddRange(new Control[]
        {
            Buton("Yenile", Yenile),
            Buton("Excel'e Aktar", ExcelAktar),
            Buton("Yazdır / PDF", () => grid.ShowRibbonPrintPreview()),
            Etiket("Tarih aralığı:"), dtBaslangic, Etiket("–"), dtBitis,
            lblOzet
        });

        Controls.Add(grid);
        Controls.Add(arac);
        Load += (s, e) => Yenile();
    }

    private static SimpleButton Buton(string metin, Action islem)
    {
        var b = new SimpleButton { Text = metin, Size = new Size(120, 34), Margin = new Padding(0, 0, 8, 0) };
        b.Click += (s, e) => islem();
        return b;
    }

    private static LabelControl Etiket(string metin) =>
        new() { Text = metin, Margin = new Padding(16, 9, 6, 0) };

    public void Yenile()
    {
        if (dtBaslangic.EditValue is not DateTime bas || dtBitis.EditValue is not DateTime bit) return;
        var baslangic = bas.Date;
        var bitis = bit.Date.AddDays(1);

        Mesaj.Dene(() =>
        {
            grid.DataSource = _raporService.Odemeler(baslangic, bitis)
                .Select(o => new OdemeSatiri(
                    o.Id,
                    o.OdemeTarihi,
                    o.Uye.AdSoyad,
                    o.Tutar,
                    RaporService.YontemMetni(o.Yontem),
                    o.Aciklama,
                    o.Personel?.AdSoyad ?? "-"))
                .ToList();

            gridView.ViewCaption = $"Ödemeler  ({bas:dd.MM.yyyy} - {bit:dd.MM.yyyy})";
            BicimleriAyarla();

            var yontemler = _raporService.YontemeGore(baslangic, bitis);
            lblOzet.Text = yontemler.Count == 0
                ? "Bu aralıkta ödeme yok."
                : string.Join("   •   ", yontemler.Select(y => $"{y.Yontem}: {y.Toplam:c2}"));
        });
    }

    private void BicimleriAyarla()
    {
        if (gridView.Columns[nameof(OdemeSatiri.Tarih)] is { } tarih)
        {
            tarih.DisplayFormat.FormatType = FormatType.DateTime;
            tarih.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        }

        if (gridView.Columns[nameof(OdemeSatiri.Tutar)] is { } tutar)
        {
            tutar.DisplayFormat.FormatType = FormatType.Numeric;
            tutar.DisplayFormat.FormatString = "c2";

            if (!_ozetlerEklendi)
            {
                // Alt satırda genel toplam, gruplarda ara toplam
                tutar.Summary.Add(SummaryItemType.Sum, nameof(OdemeSatiri.Tutar), "Toplam: {0:c2}");
                gridView.Columns[nameof(OdemeSatiri.Uye)]?.Summary.Add(SummaryItemType.Count, nameof(OdemeSatiri.Uye), "{0} ödeme");
                gridView.GroupSummary.Add(SummaryItemType.Sum, nameof(OdemeSatiri.Tutar), tutar, "Ara toplam: {0:c2}");
                _ozetlerEklendi = true;
            }
        }

        gridView.BestFitColumns();
    }

    private void ExcelAktar()
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
            FileName = $"Odemeler_{DateTime.Now:yyyyMMdd}.xlsx"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        if (Mesaj.Dene(() => grid.ExportToXlsx(dialog.FileName)))
            Mesaj.Bilgi("Ödemeler Excel'e aktarıldı.");
    }
}