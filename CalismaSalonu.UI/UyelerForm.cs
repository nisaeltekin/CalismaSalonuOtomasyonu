using System.ComponentModel;
using CalismaSalonu.Business;
using CalismaSalonu.Entities;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace CalismaSalonu.UI;

/// <summary>Paket türlerinin listelerde kullanılan renkleri (tek yerden yönetilir).</summary>
public static class PaketRenkleri
{
    public static readonly Color Saatlik = Color.FromArgb(204, 229, 255);   // mavi
    public static readonly Color Gunluk = Color.FromArgb(255, 243, 205);    // sarı
    public static readonly Color Haftalik = Color.FromArgb(212, 237, 218);  // yeşil
    public static readonly Color Aylik = Color.FromArgb(248, 215, 218);     // kırmızı

    public static Color? Getir(string? turAdi) => turAdi switch
    {
        "Saatlik" => Saatlik,
        "Günlük" => Gunluk,
        "Haftalık" => Haftalik,
        "Aylık" => Aylik,
        _ => null
    };
}

/// <summary>Grid'de gösterilecek satır. DisplayName sütun başlıklarını belirler.</summary>
public record UyeListeSatiri(
    [property: Browsable(false)] int Id,
    [property: DisplayName("Ad Soyad")] string AdSoyad,
    [property: DisplayName("TC Kimlik No")] string TcKimlikNo,
    [property: DisplayName("Telefon")] string Telefon,
    [property: DisplayName("E-posta")] string? Eposta,
    [property: DisplayName("Okul / Bölüm")] string? OkulBolum,
    [property: DisplayName("Geçerli Paket")] string GecerliPaket,
    [property: DisplayName("Paket Türü")] string PaketTuru,
    [property: DisplayName("Paket Bitiş")] DateTime? PaketBitis,
    [property: DisplayName("Kayıt Tarihi")] DateTime KayitTarihi);

public class UyelerForm : XtraForm, IYenilenebilirForm
{
    public void Yenile() => Yukle();
    private static readonly Font KalinFont = new("Segoe UI", 9.75f, FontStyle.Bold);

    private readonly UyeService _uyeService = new();
    private readonly GridControl grid = new() { Dock = DockStyle.Fill };
    private readonly GridView gridView;

    public UyelerForm()
    {
        Text = "Üyeler";

        gridView = new GridView(grid);
        grid.MainView = gridView;
        gridView.OptionsBehavior.Editable = false;
        gridView.OptionsView.ShowGroupPanel = false;
        gridView.OptionsSelection.EnableAppearanceFocusedCell = false;
        gridView.OptionsFind.AlwaysVisible = true;
        gridView.OptionsFind.FindNullPrompt = "Ad, TC veya telefon ile ara...";
        gridView.OptionsFind.ShowFindButton = false;
        gridView.OptionsFind.ShowClearButton = false;
        gridView.OptionsFind.FindMode = FindMode.Always;
        gridView.DoubleClick += (s, e) => Duzenle();
        gridView.RowStyle += GridView_RowStyle;
        gridView.RowCellStyle += GridView_RowCellStyle;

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
            Buton("Yeni Üye", Yeni),
            Buton("Düzenle", Duzenle),
            Buton("Sil", Sil),
            Buton("Paket Sat", PaketSat),
            Buton("Yenile", Yukle),
            Buton("Excel'e Aktar", ExcelAktar),
            Lejant("Saatlik", PaketRenkleri.Saatlik, solBosluk: 32),
            Lejant("Günlük", PaketRenkleri.Gunluk),
            Lejant("Haftalık", PaketRenkleri.Haftalik),
            Lejant("Aylık", PaketRenkleri.Aylik)
        });

        Controls.Add(grid);   // önce Fill
        Controls.Add(arac);   // sonra Top
        Load += (s, e) => Yukle();
    }

    private static SimpleButton Buton(string metin, Action islem)
    {
        var b = new SimpleButton { Text = metin, Size = new Size(120, 34), Margin = new Padding(0, 0, 8, 0) };
        b.Click += (s, e) => islem();
        return b;
    }

    private static LabelControl Lejant(string metin, Color renk, int solBosluk = 8)
    {
        var etiket = new LabelControl
        {
            Text = metin,
            AutoSizeMode = LabelAutoSizeMode.None,
            BorderStyle = BorderStyles.Simple,
            Margin = new Padding(solBosluk, 5, 0, 0)
        };
        etiket.Size = new Size(TextRenderer.MeasureText(metin, etiket.Font).Width + 24, 24);
        etiket.Appearance.BackColor = renk;
        etiket.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
        return etiket;
    }

    private void Yukle()
    {
        Mesaj.Dene(() =>
        {
            var simdi = DateTime.Now;
            grid.DataSource = _uyeService.ListeleAboneliklerle()
                .Select(u => SatiraDonustur(u, simdi))
                .ToList();
            BicimleriAyarla();
        });
    }

    private static UyeListeSatiri SatiraDonustur(Uye u, DateTime simdi)
    {
        var abonelik = u.GecerliAbonelik(simdi);
        return new UyeListeSatiri(
            u.Id, u.AdSoyad, u.TcKimlikNo, u.Telefon, u.Eposta, u.OkulBolum,
            abonelik?.Paket.Ad ?? "Yok",
            abonelik?.Paket.TurAdi ?? "-",
            abonelik?.BitisTarihi,
            u.OlusturmaTarihi);
    }

    private void BicimleriAyarla()
    {
        foreach (var alan in new[] { nameof(UyeListeSatiri.PaketBitis), nameof(UyeListeSatiri.KayitTarihi) })
        {
            var sutun = gridView.Columns[alan];
            if (sutun is null) continue;
            sutun.DisplayFormat.FormatType = FormatType.DateTime;
            sutun.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        }
        gridView.BestFitColumns();
    }

    /// <summary>Satırı paket türüne göre renklendirir. Paketi olmayanlar gri yazılır.</summary>
    private void GridView_RowStyle(object sender, RowStyleEventArgs e)
    {
        if (gridView.GetRow(e.RowHandle) is not UyeListeSatiri satir) return;

        if (satir.GecerliPaket == "Yok")
        {
            e.Appearance.ForeColor = Color.Gray;
            return;
        }

        if (PaketRenkleri.Getir(satir.PaketTuru) is { } renk)
        {
            e.Appearance.BackColor = renk;
            e.HighPriority = true;
        }
    }

    /// <summary>Paketi 3 gün içinde bitecek üyelerin bitiş hücresi kırmızı ve kalın yazılır.</summary>
    private void GridView_RowCellStyle(object sender, RowCellStyleEventArgs e)
    {
        if (e.Column.FieldName != nameof(UyeListeSatiri.PaketBitis)) return;

        if (gridView.GetRow(e.RowHandle) is UyeListeSatiri { PaketBitis: { } bitis }
            && bitis < DateTime.Now.AddDays(3))
        {
            e.Appearance.ForeColor = Color.Firebrick;
            e.Appearance.Font = KalinFont;
        }
    }

    private UyeListeSatiri? Secili()
    {
        var satir = gridView.GetFocusedRow() as UyeListeSatiri;
        if (satir is null)
            Mesaj.Uyari("Lütfen listeden bir üye seçin.");
        return satir;
    }

    private void Yeni()
    {
        using var form = new UyeDuzenleForm();
        if (form.ShowDialog(this) == DialogResult.OK)
            Yukle();
    }

    private void Duzenle()
    {
        if (Secili() is not { } satir) return;
        Mesaj.Dene(() =>
        {
            using var form = new UyeDuzenleForm(satir.Id);
            if (form.ShowDialog(this) == DialogResult.OK)
                Yukle();
        });
    }

    private void Sil()
    {
        if (Secili() is not { } satir) return;
        if (!Mesaj.Onay($"{satir.AdSoyad} adlı üyeyi silmek istediğinize emin misiniz?")) return;

        if (Mesaj.Dene(() => _uyeService.Sil(satir.Id)))
            Yukle();
    }

    private void PaketSat()
    {
        if (Secili() is not { } satir) return;
        Mesaj.Dene(() =>
        {
            using var form = new PaketSatisForm(satir.Id, satir.AdSoyad);
            if (form.ShowDialog(this) == DialogResult.OK)
                Yukle();
        });
    }

    private void ExcelAktar()
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
            FileName = $"Uyeler_{DateTime.Now:yyyyMMdd}.xlsx"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        if (Mesaj.Dene(() => grid.ExportToXlsx(dialog.FileName)))
            Mesaj.Bilgi("Üye listesi Excel'e aktarıldı.");
    }
}