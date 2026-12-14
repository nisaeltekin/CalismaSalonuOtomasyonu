using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace CalismaSalonu.UI;

/// <summary>
/// Listeleme ekranlarının ortak soyut atası (generic + Template Method).
/// Araç çubuğu, aranabilir liste, yeni/düzenle/sil ve Excel'e aktarma burada bir kez yazılır;
/// alt sınıflar yalnızca verinin nereden geleceğini ve hangi pencerenin açılacağını söyler.
/// </summary>
public abstract class ListeFormu<TSatir> : XtraForm, IYenilenebilirForm, IYeniKayitEkrani where TSatir : class
{
    protected readonly GridControl Grid = new() { Dock = DockStyle.Fill };
    protected readonly GridView GridView;
    protected readonly AracPaneli Arac = new();
    private readonly SatirIslemSutunu _islemSutunu;

    /// <summary>Araç çubuğunun sol tarafı (alt sınıflar buraya buton ekleyebilir).</summary>
    protected FlowLayoutPanel AracCubugu => Arac.Sol;

    protected ListeFormu(string baslik, string aramaIpucu)
    {
        Text = baslik;

        GridView = new GridView(Grid);
        Grid.MainView = GridView;
        ListeGorunumu.Uygula(GridView);
        GridView.OptionsView.ShowGroupPanel = false;
        GridView.OptionsSelection.EnableAppearanceFocusedCell = false;
        GridView.OptionsFind.AlwaysVisible = true;
        GridView.OptionsFind.FindNullPrompt = aramaIpucu;
        GridView.OptionsFind.ShowFindButton = false;
        GridView.OptionsFind.ShowClearButton = false;
        GridView.OptionsFind.FindMode = FindMode.Always;
        GridView.DoubleClick += (s, e) =>
        {
            if (GridView.GetFocusedRow() is TSatir satir) DuzenleTikla(satir);
        };

        // Her satırın solunda: düzenle, (alt sınıfın ek işlemleri), sil
        var islemler = new List<SatirIslemi>
        {
            new("Düzenle", Ikonlar.Duzenle, satir => DuzenleTikla((TSatir)satir))
        };
        islemler.AddRange(EkSatirIslemleri());
        islemler.Add(new SatirIslemi(SilButonMetni, SilIkonu, satir => SilTikla((TSatir)satir),
                                     satir => SilinebilirMi((TSatir)satir)));
        _islemSutunu = new SatirIslemSutunu(GridView, islemler.ToArray());

        if (YeniKayitDestekleniyor)
            AracCubugu.Controls.Add(ArayuzYardimci.MetinliButon("Yeni", Ikonlar.Yeni, YeniTikla, 100, "Yeni kayıt (Ctrl+N)"));
        Arac.SagaEkle(
            ArayuzYardimci.IkonButon(Ikonlar.Excel, "Excel'e aktar", ExcelAktar),
            ArayuzYardimci.IkonButon(Ikonlar.Yenile, "Yenile (F5)", Yenile));

        Controls.Add(Grid);
        Controls.Add(Arac);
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

    /// <summary>Sil ikonunun ipucu metni (örn. "Kullanım dışı bırak").</summary>
    protected virtual string SilButonMetni => "Sil";
    protected virtual SvgImage SilIkonu => Ikonlar.Sil;
    protected virtual bool SilinebilirMi(TSatir satir) => true;

    /// <summary>Düzenle ile Sil arasına eklenecek satır işlemleri.</summary>
    protected virtual IEnumerable<SatirIslemi> EkSatirIslemleri() => Enumerable.Empty<SatirIslemi>();

    protected virtual string SilmeSorusu(TSatir satir) =>
        $"\"{SatirAdi(satir)}\" kaydını silmek istediğinize emin misiniz?";

    protected virtual void BicimleriAyarla() { }

    // ---------- Ortak davranış ----------

    public void Yenile()
    {
        Mesaj.Dene(() =>
        {
            Grid.DataSource = SatirlariGetir();
            _islemSutunu.Uygula();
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

    /// <summary>Ctrl+N kısayolu.</summary>
    public void YeniKayit()
    {
        if (YeniKayitDestekleniyor) YeniTikla();
    }

    private void YeniTikla()
    {
        bool kaydedildi = false;
        if (Mesaj.Dene(() => kaydedildi = YeniKayitAc()) && kaydedildi)
            Yenile();
    }

    private void DuzenleTikla(TSatir satir)
    {
        bool kaydedildi = false;
        if (Mesaj.Dene(() => kaydedildi = DuzenlemeAc(SatirId(satir))) && kaydedildi)
            Yenile();
    }

    private void SilTikla(TSatir satir)
    {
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