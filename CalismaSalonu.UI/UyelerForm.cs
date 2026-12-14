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
    [property: DisplayName("Masa")] string Masa,
    [property: DisplayName("TC Kimlik No")] string TcKimlikNo,
    [property: DisplayName("Telefon")] string Telefon,
    [property: DisplayName("E-posta")] string? Eposta,
    [property: DisplayName("Okul / Bölüm")] string? OkulBolum,
    [property: DisplayName("Geçerli Paket")] string GecerliPaket,
    [property: DisplayName("Paket Türü")] string PaketTuru,
    [property: DisplayName("Paket Bitiş")] DateTime? PaketBitis,
    [property: DisplayName("Kayıt Tarihi")] DateTime KayitTarihi);

public class UyelerForm : XtraForm, IYenilenebilirForm, IYeniKayitEkrani
{
    public void Yenile() => Yukle();
    public void YeniKayit() => Yeni();
    private static readonly Font KalinFont = new("Segoe UI", 9.75f, FontStyle.Bold);

    private readonly UyeService _uyeService = new();
    private readonly GridControl grid = new() { Dock = DockStyle.Fill };
    private readonly GridView gridView;
    private readonly SatirIslemSutunu islemSutunu;

    public UyelerForm()
    {
        Text = "Üyeler";

        gridView = new GridView(grid);
        grid.MainView = gridView;
        ListeGorunumu.Uygula(gridView);
        gridView.OptionsView.ShowGroupPanel = false;
        gridView.OptionsSelection.EnableAppearanceFocusedCell = false;
        gridView.OptionsFind.AlwaysVisible = true;
        gridView.OptionsFind.FindNullPrompt = "Ad, TC veya telefon ile ara...";
        gridView.OptionsFind.ShowFindButton = false;
        gridView.OptionsFind.ShowClearButton = false;
        gridView.OptionsFind.FindMode = FindMode.Always;
        gridView.DoubleClick += (s, e) =>
        {
            if (gridView.GetFocusedRow() is UyeListeSatiri satir) Duzenle(satir);
        };
        gridView.RowStyle += GridView_RowStyle;
        gridView.RowCellStyle += GridView_RowCellStyle;

        // Her satırın solunda: düzenle, paket sat, sil
        islemSutunu = new SatirIslemSutunu(gridView,
            new SatirIslemi("Düzenle", Ikonlar.Duzenle, satir => Duzenle((UyeListeSatiri)satir)),
            new SatirIslemi("Paket sat", Ikonlar.Paket, satir => PaketSat((UyeListeSatiri)satir)),
            new SatirIslemi("Sil", Ikonlar.Sil, satir => Sil((UyeListeSatiri)satir)));

        var arac = new AracPaneli();
        arac.Sol.Controls.AddRange(new Control[]
        {
            ArayuzYardimci.MetinliButon("Yeni Üye", Ikonlar.Yeni, Yeni, ipucu: "Yeni üye (Ctrl+N)"),
            Lejant("Saatlik", PaketRenkleri.Saatlik, solBosluk: 24),
            Lejant("Günlük", PaketRenkleri.Gunluk),
            Lejant("Haftalık", PaketRenkleri.Haftalik),
            Lejant("Aylık", PaketRenkleri.Aylik)
        });
        arac.SagaEkle(
            ArayuzYardimci.IkonButon(Ikonlar.Excel, "Excel'e aktar", ExcelAktar),
            ArayuzYardimci.IkonButon(Ikonlar.Yenile, "Yenile (F5)", Yukle));

        Controls.Add(grid);   // önce Fill
        Controls.Add(arac);   // sonra Top
        Load += (s, e) => Yukle();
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
            var oturanlar = new OturumService().AktifOturumlar()
                .ToDictionary(o => o.UyeId, o => o.Masa.MasaNo);
            grid.DataSource = _uyeService.ListeleAboneliklerle()
                .Select(u => SatiraDonustur(u, simdi, oturanlar.GetValueOrDefault(u.Id)))
                .ToList();
            islemSutunu.Uygula();
            BicimleriAyarla();
        });
    }

    /// <param name="masaNo">Üye şu an salondaysa oturduğu masa, değilse null.</param>
    private static UyeListeSatiri SatiraDonustur(Uye u, DateTime simdi, string? masaNo)
    {
        var abonelik = u.GecerliAbonelik(simdi);
        return new UyeListeSatiri(
            u.Id, u.AdSoyad, masaNo ?? "-", u.TcKimlikNo, u.Telefon, u.Eposta, u.OkulBolum,
            abonelik is null ? (masaNo is null ? "Yok" : PaketsizOturuyor)
                : abonelik.IlkGirisBekleniyor ? $"{abonelik.Paket.Ad} · ilk girişte başlar"
                : abonelik.Paket.Ad,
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

    /// <summary>Eski kayıtlarda kalmış tutarsızlık: paketi yok ama masada oturuyor (çıkış yapılmalı).</summary>
    private const string PaketsizOturuyor = "Yok · paketsiz oturuyor!";

    /// <summary>
    /// Paketi 3 gün içinde bitecek üyelerin bitiş hücresi, paketsiz oturanların paket hücresi kırmızı ve kalın yazılır.
    /// </summary>
    private void GridView_RowCellStyle(object sender, RowCellStyleEventArgs e)
    {
        if (e.Column.FieldName == nameof(UyeListeSatiri.GecerliPaket)
            && gridView.GetRow(e.RowHandle) is UyeListeSatiri { GecerliPaket: PaketsizOturuyor })
        {
            e.Appearance.ForeColor = Color.Firebrick;
            e.Appearance.Font = KalinFont;
            return;
        }

        if (e.Column.FieldName != nameof(UyeListeSatiri.PaketBitis)) return;

        if (gridView.GetRow(e.RowHandle) is UyeListeSatiri { PaketBitis: { } bitis }
            && bitis < DateTime.Now.AddDays(3))
        {
            e.Appearance.ForeColor = Color.Firebrick;
            e.Appearance.Font = KalinFont;
        }
    }

    private void Yeni()
    {
        using var form = new UyeDuzenleForm();
        if (form.ShowDialog(this) == DialogResult.OK)
            Yukle();
    }

    private void Duzenle(UyeListeSatiri satir)
    {
        Mesaj.Dene(() =>
        {
            using var form = new UyeDuzenleForm(satir.Id);
            if (form.ShowDialog(this) == DialogResult.OK)
                Yukle();
        });
    }

    private void Sil(UyeListeSatiri satir)
    {
        if (!Mesaj.Onay($"{satir.AdSoyad} adlı üyeyi silmek istediğinize emin misiniz?")) return;

        if (Mesaj.Dene(() => _uyeService.Sil(satir.Id)))
            Yukle();
    }

    private void PaketSat(UyeListeSatiri satir)
    {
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