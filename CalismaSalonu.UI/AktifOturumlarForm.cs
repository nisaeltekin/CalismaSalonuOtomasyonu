using System.ComponentModel;
using CalismaSalonu.Business;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace CalismaSalonu.UI;

public record AktifOturumSatiri(
    [property: Browsable(false)] int Id,
    [property: DisplayName("Masa")] string MasaNo,
    [property: DisplayName("Salon")] string Salon,
    [property: DisplayName("Üye")] string Uye,
    [property: DisplayName("Giriş")] DateTime Giris,
    [property: DisplayName("Süre")] string Sure,
    [property: DisplayName("Paket")] string Paket,
    [property: DisplayName("Tahmini Ücret")] decimal TahminiUcret);

/// <summary>Şu an salonda oturan üyelerin listesi.</summary>
public class AktifOturumlarForm : XtraForm, IYenilenebilirForm
{
    public void Yenile() => Yukle();
    private readonly OturumService _oturumService = new();
    private readonly GridControl grid = new() { Dock = DockStyle.Fill };
    private readonly GridView gridView;
    private readonly SatirIslemSutunu islemSutunu;
    private readonly LabelControl lblOzet = new();
    private readonly System.Windows.Forms.Timer yenilemeTimer = new() { Interval = 30_000 };

    public AktifOturumlarForm()
    {
        Text = "Aktif Oturumlar";

        gridView = new GridView(grid);
        grid.MainView = gridView;
        ListeGorunumu.Uygula(gridView);
        gridView.OptionsView.ShowGroupPanel = false;
        gridView.OptionsView.ShowFooter = true;                      // alt toplam satırı
        gridView.OptionsSelection.EnableAppearanceFocusedCell = false;
        gridView.OptionsFind.AlwaysVisible = true;
        gridView.OptionsFind.FindNullPrompt = "Üye adı veya masa numarası ile ara...";
        gridView.OptionsFind.ShowFindButton = false;
        gridView.OptionsFind.ShowClearButton = false;
        gridView.OptionsFind.FindMode = FindMode.Always;
        gridView.DoubleClick += (s, e) =>
        {
            if (gridView.GetFocusedRow() is AktifOturumSatiri satir) CikisYap(satir);
        };
        islemSutunu = new SatirIslemSutunu(gridView,
            new SatirIslemi("Çıkış yap", Ikonlar.Cikis, satir => CikisYap((AktifOturumSatiri)satir)));

        lblOzet.Appearance.Font = new Font("Segoe UI Semibold", 10f);
        lblOzet.Margin = new Padding(4, 8, 0, 0);

        var arac = new AracPaneli();
        arac.Sol.Controls.Add(lblOzet);
        arac.SagaEkle(
            ArayuzYardimci.IkonButon(Ikonlar.Excel, "Excel'e aktar", ExcelAktar),
            ArayuzYardimci.IkonButon(Ikonlar.Yenile, "Yenile (F5)", Yukle));

        Controls.Add(grid);
        Controls.Add(arac);

        Load += (s, e) => Yukle();
        yenilemeTimer.Tick += (s, e) => Yukle();
        yenilemeTimer.Start();
        FormClosed += (s, e) => yenilemeTimer.Dispose();
    }

    private static string SureMetni(TimeSpan sure) => $"{(int)sure.TotalHours} sa {sure.Minutes:00} dk";

    private void Yukle()
    {
        Mesaj.Dene(() =>
        {
            var liste = _oturumService.AktifOturumlar()
                .Select(o => new AktifOturumSatiri(
                    o.Id,
                    o.Masa.MasaNo,
                    o.Masa.Salon.Ad,
                    o.Uye.AdSoyad,
                    o.GirisZamani,
                    o.PlanlananBitis is { } bitis ? $"{bitis:dd.MM HH:mm}'e kadar" : SureMetni(o.Sure),
                    o.UyeAbonelik?.Paket.Ad ?? "-",
                    _oturumService.TahminiUcret(o)))
                .ToList();

            grid.DataSource = liste;
            islemSutunu.Uygula();
            BicimleriAyarla();

            lblOzet.Text = liste.Count == 0
                ? "Şu an salonda kimse yok."
                : $"Salonda {liste.Count} kişi var.";
        });
    }

    private void BicimleriAyarla()
    {
        if (gridView.Columns[nameof(AktifOturumSatiri.Giris)] is { } giris)
        {
            giris.DisplayFormat.FormatType = FormatType.DateTime;
            giris.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        }

        if (gridView.Columns[nameof(AktifOturumSatiri.TahminiUcret)] is { } ucret)
        {
            ucret.DisplayFormat.FormatType = FormatType.Numeric;
            ucret.DisplayFormat.FormatString = "c2";
            if (ucret.Summary.Count == 0)
                ucret.Summary.Add(SummaryItemType.Sum, nameof(AktifOturumSatiri.TahminiUcret), "Toplam: {0:c2}");
        }

        gridView.BestFitColumns();
    }

    private void CikisYap(AktifOturumSatiri satir)
    {
        yenilemeTimer.Stop();
        Mesaj.Dene(() =>
        {
            using var form = new OturumKapatForm(satir.Id);
            if (form.ShowDialog(this) == DialogResult.OK)
                Yukle();
        });
        yenilemeTimer.Start();
    }

    private void ExcelAktar()
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
            FileName = $"AktifOturumlar_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        if (Mesaj.Dene(() => grid.ExportToXlsx(dialog.FileName)))
            Mesaj.Bilgi("Liste Excel'e aktarıldı.");
    }
}