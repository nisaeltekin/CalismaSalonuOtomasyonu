using System.ComponentModel;
using CalismaSalonu.Business;
using CalismaSalonu.Entities;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;

namespace CalismaSalonu.UI;

public record UyeSecimSatiri(
    [property: Browsable(false)] int Id,
    [property: DisplayName("Ad Soyad")] string AdSoyad,
    [property: DisplayName("TC Kimlik No")] string TcKimlikNo,
    [property: DisplayName("Telefon")] string Telefon,
    [property: DisplayName("Geçerli Paket")] string Paket,
    [property: DisplayName("Durum")] string Durum);

public class OturumAcForm : XtraForm
{
    private readonly UyeService _uyeService = new();
    private readonly OturumService _oturumService = new();
    private readonly Masa _masa;

    private readonly SearchLookUpEdit slkUye = new();
    private readonly SimpleButton btnGiris = ArayuzYardimci.AnaButon("Giriş Yap");
    private readonly SimpleButton btnIptal = new() { Text = "İptal" };

    public OturumAcForm(Masa masa, Rezervasyon? rezervasyon)
    {
        _masa = masa;
        ArayuzYardimci.DialogAyarla(this, $"Masaya Giriş - {masa.MasaNo}", 520, 270);

        // Şu an başka bir masada oturan üyeler listede gösterilmez (aynı anda iki masaya oturamaz)
        UyeSecimYardimcisi.Hazirla(slkUye, _uyeService, oturanlariGizle: true);

        // Masa rezerveyse rezervasyon sahibi otomatik seçilir
        if (rezervasyon is not null)
            slkUye.EditValue = rezervasyon.UyeId;

        var lblMasa = new LabelControl
        {
            Text = MasaBilgisi(masa, rezervasyon),
            AutoSizeMode = LabelAutoSizeMode.Vertical
        };
        lblMasa.Appearance.ForeColor = Color.Gray;

        var layout = new LayoutControl { Dock = DockStyle.Fill };
        layout.AddItem("Masa", lblMasa);
        layout.AddItem("Üye", slkUye);
        layout.AddItem(" ", UyeSecimYardimcisi.YeniUyeButonu(this, slkUye, _uyeService));

        Controls.Add(layout);
        Controls.Add(ArayuzYardimci.AltButonPaneli(btnIptal, btnGiris));

        btnGiris.Click += (s, e) => GirisYap();
        btnIptal.DialogResult = DialogResult.Cancel;
        CancelButton = btnIptal;
        AcceptButton = btnGiris;   // Enter ile kaydet
    }

    private static string MasaBilgisi(Masa masa, Rezervasyon? rezervasyon)
    {
        var parcalar = new List<string> { masa.MasaNo, masa.PrizVar ? "Priz var" : "Priz yok" };
        if (masa.CamKenari)
            parcalar.Add("Cam kenarı");

        var metin = string.Join("  •  ", parcalar);
        if (rezervasyon is not null)
            metin += $"\nRezerve: {rezervasyon.BaslangicZamani:HH:mm} - {rezervasyon.BitisZamani:HH:mm}";
        return metin;
    }

    private void GirisYap()
    {
        if (slkUye.EditValue is not int uyeId)
        {
            Mesaj.Uyari("Lütfen bir üye seçin.");
            return;
        }

        try
        {
            var oturum = _oturumService.GirisYap(uyeId, _masa.Id);

            Mesaj.Bilgi(oturum.PlanlananBitis is { } bitis
                ? $"Masa {_masa.MasaNo}, {bitis:dd.MM.yyyy dddd} saat {bitis:HH:mm}'e kadar bu üyeye ayrıldı."
                : $"Masa {_masa.MasaNo} için giriş yapıldı. Saatlik ücret çıkışta hesaplanacak.");

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (GecerliAbonelikYokException ex)
        {
            // Paketi yoksa: paket sat, sonra girişi otomatik tekrarla
            if (!Mesaj.Onay(ex.Message + "\n\nŞimdi paket satmak ister misiniz?")) return;

            using var paketFormu = new PaketSatisForm(uyeId, slkUye.Text);
            if (paketFormu.ShowDialog(this) == DialogResult.OK)
                GirisYap();
        }
        catch (Exception ex) when (ex is IsKuraliException or ArgumentException)
        {
            Mesaj.Uyari(ex.Message);
        }
        catch (Exception ex)
        {
            Mesaj.Hata("Beklenmeyen bir hata oluştu:\n\n" + (ex.InnerException?.Message ?? ex.Message));
        }
    }
}