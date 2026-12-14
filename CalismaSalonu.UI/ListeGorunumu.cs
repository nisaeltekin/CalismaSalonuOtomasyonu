using DevExpress.XtraGrid.Views.Grid;

namespace CalismaSalonu.UI;

/// <summary>Bütün listelerin ortak görünümü: daha yüksek satırlar, kalın başlıklar, hafif çizgili satırlar.</summary>
public static class ListeGorunumu
{
    private static readonly Font BaslikFontu = new("Segoe UI Semibold", 9.75f);

    public static void Uygula(GridView view)
    {
        view.RowHeight = 30;
        view.ColumnPanelRowHeight = 34;
        view.OptionsView.ShowIndicator = false;
        view.OptionsView.EnableAppearanceEvenRow = true;   // zebra: renk temadan gelir
        view.Appearance.HeaderPanel.Font = BaslikFontu;
        view.Appearance.HeaderPanel.Options.UseFont = true;
    }
}
