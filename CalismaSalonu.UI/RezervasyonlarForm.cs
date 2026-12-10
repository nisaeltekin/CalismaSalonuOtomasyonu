using System.ComponentModel;
using CalismaSalonu.Business;
using CalismaSalonu.Entities;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace CalismaSalonu.UI;

public record RezervasyonSatiri(
    [property: Browsable(false)] int Id,
    [property: Browsable(false)] RezervasyonDurumu DurumKodu,
    [property: DisplayName("Tarih")] DateTime Tarih,
    [property: DisplayName("Başlangıç")] string Baslangic,
    [property: DisplayName("Bitiş")] string Bitis,
    [property: DisplayName("Masa")] string MasaNo,
    [property: DisplayName("Salon")] string Salon,
    [property: DisplayName("Üye")] string Uye,
    [property: DisplayName("Durum")] string Durum,
    [property: DisplayName("Not")] string? Not);

public class RezervasyonlarForm : XtraForm, IYenilenebilirForm
{
    public void Yenile() => Yukle();
    private readonly RezervasyonService _rezervasyonService = new();
    private readonly GridControl grid = new() { Dock = DockStyle.Fill };
    private readonly GridView gridView;
    private readonly DateEdit dtBaslangic = new() { Width = 130 };
    private readonly DateEdit dtBitis = new() { Width = 130 };

    public RezervasyonlarForm()
    {
        Text = "Rezervasyonlar";

        gridView = new GridView(grid);
        grid.MainView = gridView;
        gridView.OptionsBehavior.Editable = false;
        gridView.OptionsView.ShowGroupPanel = false;
        gridView.OptionsSelection.EnableAppearanceFocusedCell = false;
        gridView.OptionsFind.AlwaysVisible = true;
        gridView.OptionsFind.FindNullPrompt = "Üye adı veya masa numarası ile ara...";
        gridView.OptionsFind.ShowFindButton = false;
        gridView.OptionsFind.ShowClearButton = false;
        gridView.OptionsFind.FindMode = FindMode.Always;
        gridView.RowStyle += GridView_RowStyle;

        // Varsayılan aralık: bugünden itibaren 7 gün
        dtBaslangic.EditValue = DateTime.Today;
        dtBitis.EditValue = DateTime.Today.AddDays(7);
        dtBaslangic.Margin = dtBitis.Margin = new Padding(0, 4, 8, 0);
        dtBaslangic.EditValueChanged += (s, e) => Yukle();
        dtBitis.EditValueChanged += (s, e) => Yukle();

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
            Buton("Yeni Rezervasyon", Yeni, 140),
            Buton("İptal Et", () => DurumDegistir(RezervasyonDurumu.IptalEdildi)),
            Buton("Gelmedi", () => DurumDegistir(RezervasyonDurumu.Gelmedi)),
            Buton("Yenile", Yukle),
            Etiket("Tarih aralığı:"), dtBaslangic, Etiket("–"), dtBitis
        });

        Controls.Add(grid);
        Controls.Add(arac);
        Load += (s, e) => Yukle();
    }

    private static SimpleButton Buton(string metin, Action islem, int genislik = 120)
    {
        var b = new SimpleButton { Text = metin, Size = new Size(genislik, 34), Margin = new Padding(0, 0, 8, 0) };
        b.Click += (s, e) => islem();
        return b;
    }

    private static LabelControl Etiket(string metin) =>
        new() { Text = metin, Margin = new Padding(16, 9, 6, 0) };

    private static string DurumMetni(RezervasyonDurumu durum) => durum switch
    {
        RezervasyonDurumu.Bekliyor => "Bekliyor",
        RezervasyonDurumu.Tamamlandi => "Tamamlandı",
        RezervasyonDurumu.IptalEdildi => "İptal edildi",
        RezervasyonDurumu.Gelmedi => "Gelmedi",
        _ => durum.ToString()
    };

    private void Yukle()
    {
        if (dtBaslangic.EditValue is not DateTime baslangic || dtBitis.EditValue is not DateTime bitis) return;

        Mesaj.Dene(() =>
        {
            _rezervasyonService.SuresiGecenleriGuncelle();   // süresi geçenler "Gelmedi" olur

            grid.DataSource = _rezervasyonService.Listele(baslangic.Date, bitis.Date.AddDays(1))
                .Select(r => new RezervasyonSatiri(
                    r.Id,
                    r.Durum,
                    r.BaslangicZamani.Date,
                    r.BaslangicZamani.ToString("HH:mm"),
                    r.BitisZamani.ToString("HH:mm"),
                    r.Masa.MasaNo,
                    r.Masa.Salon.Ad,
                    r.Uye.AdSoyad,
                    DurumMetni(r.Durum),
                    r.Not))
                .ToList();

            if (gridView.Columns[nameof(RezervasyonSatiri.Tarih)] is { } tarih)
            {
                tarih.DisplayFormat.FormatType = FormatType.DateTime;
                tarih.DisplayFormat.FormatString = "dd.MM.yyyy dddd";
            }
            gridView.BestFitColumns();
        });
    }

    /// <summary>Satırları rezervasyon durumuna göre renklendirir.</summary>
    private void GridView_RowStyle(object sender, RowStyleEventArgs e)
    {
        if (gridView.GetRow(e.RowHandle) is not RezervasyonSatiri satir) return;

        switch (satir.DurumKodu)
        {
            case RezervasyonDurumu.Bekliyor:
                e.Appearance.BackColor = Color.FromArgb(255, 243, 205);
                break;
            case RezervasyonDurumu.Tamamlandi:
                e.Appearance.BackColor = Color.FromArgb(212, 237, 218);
                break;
            case RezervasyonDurumu.Gelmedi:
                e.Appearance.BackColor = Color.FromArgb(248, 215, 218);
                break;
            case RezervasyonDurumu.IptalEdildi:
                e.Appearance.ForeColor = Color.Gray;
                break;
        }
        e.HighPriority = true;
    }

    private void Yeni()
    {
        Mesaj.Dene(() =>
        {
            using var form = new RezervasyonEkleForm();
            if (form.ShowDialog(this) == DialogResult.OK)
                Yukle();
        });
    }

    private void DurumDegistir(RezervasyonDurumu yeniDurum)
    {
        if (gridView.GetFocusedRow() is not RezervasyonSatiri satir)
        {
            Mesaj.Uyari("Lütfen listeden bir rezervasyon seçin.");
            return;
        }

        var soru = yeniDurum == RezervasyonDurumu.IptalEdildi
            ? $"{satir.Uye} adlı üyenin {satir.Tarih:dd.MM.yyyy} {satir.Baslangic} rezervasyonu iptal edilsin mi?"
            : $"{satir.Uye} adlı üye rezervasyonuna gelmedi olarak işaretlensin mi?";
        if (!Mesaj.Onay(soru)) return;

        if (Mesaj.Dene(() => _rezervasyonService.DurumDegistir(satir.Id, yeniDurum)))
            Yukle();
    }
}