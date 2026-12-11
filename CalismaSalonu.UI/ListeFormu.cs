using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace CalismaSalonu.UI;

/// <summary>
/// Listeleme ekranlarının ortak soyut atası (generic + Template Method).
/// Araç çubuğu, aranabilir liste, yeni/düzenle/sil ve Excel'e aktarma burada bir kez yazılır;
/// alt sınıflar yalnızca verinin nereden geleceğini ve hangi pencerenin açılacağını söyler.
/// </summary>
public abstract class ListeFormu<TSatir> : XtraForm, IYenilenebilirForm where TSatir : class
{
    protected readonly GridControl Grid = new() { Dock = DockStyle.Fill };
    protected readonly GridView GridView;
    protected readonly FlowLayoutPanel AracCubugu = new()
    {
        Dock = DockStyle.Top,
        Height = 52,
        Padding = new Padding(8, 8, 8, 0),
        BackColor = Color.Transparent,
        WrapContents = false
    };

    protected ListeFormu(string baslik, string aramaIpucu)
    {
        Text = baslik;

        GridView = new GridView(Grid);
        Grid.MainView = GridView;
        GridView.OptionsBehavior.Editable = false;
        GridView.OptionsView.ShowGroupPanel = false;
        GridView.OptionsSelection.EnableAppearanceFocusedCell = false;
        GridView.OptionsFind.AlwaysVisible = true;
        GridView.OptionsFind.FindNullPrompt = aramaIpucu;
        GridView.OptionsFind.ShowFindButton = false;
        GridView.OptionsFind.ShowClearButton = false;
        GridView.OptionsFind.FindMode = FindMode.Always;
        GridView.DoubleClick += (s, e) => DuzenleTikla();

        if (YeniKayitDestekleniyor)
            AracCubugu.Controls.Add(Buton("Yeni", YeniTikla));
        AracCubugu.Controls.Add(Buton("Düzenle", DuzenleTikla));
        AracCubugu.Controls.Add(Buton(SilButonMetni, SilTikla, 150));
        AracCubugu.Controls.Add(Buton("Yenile", Yenile));
        AracCubugu.Controls.Add(Buton("Excel'e Aktar", ExcelAktar));

        Controls.Add(Grid);
        Controls.Add(AracCubugu);
        Load += (s, e) => Yenile();
    }

    // ---------- Alt sınıfların dolduracağı kısımlar ----------

    protected abstract List<TSatir> SatirlariGetir();
    protected abstract int SatirId(TSatir satir);
    protected abstract string SatirAdi(TSatir satir);
    protected abstract bool DuzenlemeAc(int id);
    protected abstract void KayitSil(int id);

    /// <summary>Yeni kayıt penceresini açar; kaydedildiyse true döner.</summary>
    protected virtual bool YeniKayitAc() => false;

    protected virtual bool YeniKayitDestekleniyor => true;
    protected virtual string SilButonMetni => "Sil";

    protected virtual string SilmeSorusu(TSatir satir) =>
        $"\"{SatirAdi(satir)}\" kaydını silmek istediğinize emin misiniz?";

    protected virtual void BicimleriAyarla() { }

    // ---------- Ortak davranış ----------

    public void Yenile()
    {
        Mesaj.Dene(() =>
        {
            Grid.DataSource = SatirlariGetir();
            BicimleriAyarla();
            GridView.BestFitColumns();
        });
    }

    protected TSatir? SeciliSatir()
    {
        var satir = GridView.GetFocusedRow() as TSatir;
        if (satir is null)
            Mesaj.Uyari("Lütfen listeden bir kayıt seçin.");
        return satir;
    }

    private void YeniTikla()
    {
        bool kaydedildi = false;
        if (Mesaj.Dene(() => kaydedildi = YeniKayitAc()) && kaydedildi)
            Yenile();
    }

    private void DuzenleTikla()
    {
        if (SeciliSatir() is not { } satir) return;
        bool kaydedildi = false;
        if (Mesaj.Dene(() => kaydedildi = DuzenlemeAc(SatirId(satir))) && kaydedildi)
            Yenile();
    }

    private void SilTikla()
    {
        if (SeciliSatir() is not { } satir) return;
        if (!Mesaj.Onay(SilmeSorusu(satir))) return;
        if (Mesaj.Dene(() => KayitSil(SatirId(satir))))
            Yenile();
    }

    private void ExcelAktar()
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
            FileName = $"{Text}_{DateTime.Now:yyyyMMdd}.xlsx"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        if (Mesaj.Dene(() => Grid.ExportToXlsx(dialog.FileName)))
            Mesaj.Bilgi("Liste Excel'e aktarıldı.");
    }

    protected static SimpleButton Buton(string metin, Action islem, int genislik = 120)
    {
        var b = new SimpleButton { Text = metin, Size = new Size(genislik, 34), Margin = new Padding(0, 0, 8, 0) };
        b.Click += (s, e) => islem();
        return b;
    }

    protected void SutunBicimi(string alan, FormatType tur, string bicim)
    {
        if (GridView.Columns[alan] is not { } sutun) return;
        sutun.DisplayFormat.FormatType = tur;
        sutun.DisplayFormat.FormatString = bicim;
    }
}