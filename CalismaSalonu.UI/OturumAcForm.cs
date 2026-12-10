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
    [property: DisplayName("Geçerli Paket")] string Paket);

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
        ArayuzYardimci.DialogAyarla(this, $"Masaya Giriş - {masa.MasaNo}", 520, 230);

        // Aranabilir üye listesi (DevExpress SearchLookUpEdit)
        var simdi = DateTime.Now;
        slkUye.Properties.DataSource = _uyeService.ListeleAboneliklerle()
            .Select(u => new UyeSecimSatiri(u.Id, u.AdSoyad, u.TcKimlikNo, u.Telefon,
                                            u.GecerliAbonelik(simdi)?.Paket.Ad ?? "Yok"))
            .ToList();
        slkUye.Properties.DisplayMember = nameof(UyeSecimSatiri.AdSoyad);
        slkUye.Properties.ValueMember = nameof(UyeSecimSatiri.Id);
        slkUye.Properties.NullText = "Üye seçin veya arayın...";
        slkUye.Properties.PopupFormSize = new Size(600, 320);

        // Masa rezerveyse rezervasyon sahibi otomatik seçilir
        if (rezervasyon is not null)
            slkUye.EditValue = rezervasyon.UyeId;

        var lblMasa = new LabelControl
        {
            Text = MasaBilgisi(masa, rezervasyon),
            AutoSizeMode = LabelAutoSizeMode.Vertical
        };
        lblMasa.Appearance.ForeColor = Color.DimGray;

        var layout = new LayoutControl { Dock = DockStyle.Fill };
        layout.AddItem("Masa", lblMasa);
        layout.AddItem("Üye", slkUye);

        Controls.Add(layout);
        Controls.Add(ArayuzYardimci.AltButonPaneli(btnIptal, btnGiris));

        btnGiris.Click += (s, e) => GirisYap();
        btnIptal.DialogResult = DialogResult.Cancel;
        CancelButton = btnIptal;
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
        bool basarili = Mesaj.Dene(() =>
        {
            if (slkUye.EditValue is not int uyeId)
                throw new IsKuraliException("Lütfen bir üye seçin.");
            _oturumService.GirisYap(uyeId, _masa.Id);
        });

        if (basarili)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}