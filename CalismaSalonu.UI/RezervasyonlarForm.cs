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
    [property: Browsable(false)] int UyeId,
    [property: Browsable(false)] RezervasyonDurumu DurumKodu,
    [property: DisplayName("Masa")] string MasaNo,
    [property: DisplayName("Üye")] string Uye,
    [property: DisplayName("Başlangıç")] DateTime Baslangic,
    [property: DisplayName("Bitiş")] DateTime Bitis,
    [property: DisplayName("Salon")] string Salon,
    [property: DisplayName("Durum")] string Durum,
    [property: DisplayName("Not")] string? Not);

public class RezervasyonlarForm : XtraForm, IYenilenebilirForm, IYeniKayitEkrani
{
    public void Yenile() => Yukle();
    public void YeniKayit() => Yeni();
    private readonly RezervasyonService _rezervasyonService = new();
    private readonly GridControl grid = new() { Dock = DockStyle.Fill };
    private readonly GridView gridView;
    private readonly SatirIslemSutunu islemSutunu;
    private readonly DateEdit dtBaslangic = new() { Width = 130 };
    private readonly DateEdit dtBitis = new() { Width = 130 };

    public RezervasyonlarForm()
    {
        Text = "Rezervasyonlar";

        gridView = new GridView(grid);
        grid.MainView = gridView;
        ListeGorunumu.Uygula(gridView);
        gridView.OptionsView.ShowGroupPanel = false;
        gridView.OptionsSelection.EnableAppearanceFocusedCell = false;
        gridView.OptionsFind.AlwaysVisible = true;
        gridView.OptionsFind.FindNullPrompt = "Üye adı veya masa numarası ile ara...";
        gridView.OptionsFind.ShowFindButton = false;
        gridView.OptionsFind.ShowClearButton = false;
        gridView.OptionsFind.FindMode = FindMode.Always;
        gridView.RowStyle += GridView_RowStyle;

        // Sadece bekleyen rezervasyonlarda: geldi, gelmedi, iptal
        static bool Bekliyor(object satir) => ((RezervasyonSatiri)satir).DurumKodu == RezervasyonDurumu.Bekliyor;
        islemSutunu = new SatirIslemSutunu(gridView,
            new SatirIslemi("Geldi (masaya oturt)", Ikonlar.Geldi, satir => Geldi((RezervasyonSatiri)satir), Bekliyor),
            new SatirIslemi("Gelmedi", Ikonlar.Gelmedi, satir => Gelmedi((RezervasyonSatiri)satir), Bekliyor),
            new SatirIslemi("İptal et", Ikonlar.Iptal, satir => IptalEt((RezervasyonSatiri)satir), Bekliyor));

        // Varsayılan aralık: bugünden itibaren 7 gün
        dtBaslangic.EditValue = DateTime.Today;
        dtBitis.EditValue = DateTime.Today.AddDays(7);
        dtBaslangic.Margin = dtBitis.Margin = new Padding(0, 4, 8, 0);
        dtBaslangic.EditValueChanged += (s, e) => Yukle();
        dtBitis.EditValueChanged += (s, e) => Yukle();

        var arac = new AracPaneli();
        arac.Sol.Controls.AddRange(new Control[]
        {
            ArayuzYardimci.MetinliButon("Yeni Rezervasyon", Ikonlar.Yeni, Yeni, 160, "Yeni rezervasyon (Ctrl+N)"),
            Etiket("Tarih aralığı:"), dtBaslangic, Etiket("–"), dtBitis
        });
        arac.SagaEkle(
            ArayuzYardimci.IkonButon(Ikonlar.Excel, "Excel'e aktar", ExcelAktar),
            ArayuzYardimci.IkonButon(Ikonlar.Yenile, "Yenile (F5)", Yukle));

        Controls.Add(grid);
        Controls.Add(arac);
        Load += (s, e) => Yukle();
    }

    private static LabelControl Etiket(string metin) =>
        new() { Text = metin, Margin = new Padding(16, 9, 6, 0) };

    private static string DurumMetni(RezervasyonDurumu durum) => durum switch
    {
        RezervasyonDurumu.Bekliyor => "Bekliyor",
        RezervasyonDurumu.Tamamlandi => "Geldi",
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
                    r.UyeId,
                    r.Durum,
                    r.Masa.MasaNo,
                    r.Uye.AdSoyad,
                    r.BaslangicZamani,
                    r.BitisZamani,
                    r.Masa.Salon.Ad,
                    DurumMetni(r.Durum),
                    r.Not))
                .ToList();
            islemSutunu.Uygula();

            foreach (var alan in new[] { nameof(RezervasyonSatiri.Baslangic), nameof(RezervasyonSatiri.Bitis) })
            {
                if (gridView.Columns[alan] is not { } sutun) continue;
                sutun.DisplayFormat.FormatType = FormatType.DateTime;
                sutun.DisplayFormat.FormatString = "dd.MM.yyyy ddd HH:mm";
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

    /// <summary>Üye geldi: masaya oturtulur (masa kırmızıya döner), rezervasyon tamamlanır.</summary>
    private void Geldi(RezervasyonSatiri satir)
    {
        if (!Mesaj.Onay($"{satir.Uye} geldi olarak işaretlensin ve {satir.MasaNo} numaralı masaya oturtulsun mu?")) return;

        try
        {
            _rezervasyonService.GeldiIsaretle(satir.Id);
            Yukle();
        }
        catch (GecerliAbonelikYokException)
        {
            // Paketi yoksa paket satışı önerilir, satılırsa tekrar denenir
            if (!Mesaj.Onay($"{satir.Uye} adlı üyenin geçerli bir paketi yok.\n\nŞimdi paket satmak ister misiniz?")) return;
            using var form = new PaketSatisForm(satir.UyeId, satir.Uye);
            if (form.ShowDialog(this) == DialogResult.OK
                && Mesaj.Dene(() => _rezervasyonService.GeldiIsaretle(satir.Id)))
                Yukle();
        }
        catch (IsKuraliException ex)
        {
            Mesaj.Uyari(ex.Message);
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex.InnerException?.Message ?? ex.Message);
        }
    }

    /// <summary>Üye gelmedi: masa boşa çıkar (yeşile döner).</summary>
    private void Gelmedi(RezervasyonSatiri satir)
    {
        if (!Mesaj.Onay($"{satir.Uye} adlı üye rezervasyonuna gelmedi olarak işaretlensin mi?\nMasa {satir.MasaNo} boşa çıkacak.")) return;
        if (Mesaj.Dene(() => _rezervasyonService.DurumDegistir(satir.Id, RezervasyonDurumu.Gelmedi)))
            Yukle();
    }

    private void IptalEt(RezervasyonSatiri satir)
    {
        if (!Mesaj.Onay($"{satir.Uye} adlı üyenin {satir.Baslangic:dd.MM.yyyy HH:mm} tarihli rezervasyonu iptal edilsin mi?")) return;
        if (Mesaj.Dene(() => _rezervasyonService.DurumDegistir(satir.Id, RezervasyonDurumu.IptalEdildi)))
            Yukle();
    }

    private void ExcelAktar()
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
            FileName = $"Rezervasyonlar_{DateTime.Now:yyyyMMdd}.xlsx"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        if (Mesaj.Dene(() => grid.ExportToXlsx(dialog.FileName)))
            Mesaj.Bilgi("Rezervasyonlar Excel'e aktarıldı.");
    }
}
