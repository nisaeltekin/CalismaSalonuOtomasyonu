using CalismaSalonu.Business;
using CalismaSalonu.Entities;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;

namespace CalismaSalonu.UI;

public class OturumKapatForm : XtraForm
{
    private readonly OturumService _oturumService = new();
    private readonly int _oturumId;

    private readonly RadioGroup rdOdeme = new();
    private readonly SimpleButton btnCikis = ArayuzYardimci.AnaButon("Çıkış Yap");
    private readonly SimpleButton btnVazgec = new() { Text = "Vazgeç" };

    public OturumKapatForm(int oturumId)
    {
        _oturumId = oturumId;
        var oturum = _oturumService.Getir(oturumId);
        decimal tahminiUcret = _oturumService.TahminiUcret(oturum);

        ArayuzYardimci.DialogAyarla(this, $"Çıkış - {oturum.Masa.MasaNo}", 460, 380);

        rdOdeme.Properties.Items.AddRange(new[]
        {
            new RadioGroupItem(OdemeYontemi.Nakit, "Nakit"),
            new RadioGroupItem(OdemeYontemi.KrediKarti, "Kredi Kartı"),
            new RadioGroupItem(OdemeYontemi.Havale, "Havale")
        });
        rdOdeme.EditValue = OdemeYontemi.Nakit;
        rdOdeme.Height = 34;
        rdOdeme.Enabled = tahminiUcret > 0;   // ücretsizse ödeme seçimi gerekmez

        var lblUcret = new LabelControl
        {
            Text = tahminiUcret > 0 ? $"{tahminiUcret:c2}" : "Ücretsiz (paket kapsamında)"
        };
        lblUcret.Appearance.Font = new Font("Segoe UI Semibold", 14f);

        var paket = oturum.UyeAbonelik?.Paket;

        var layout = new LayoutControl { Dock = DockStyle.Fill };
        layout.AddItem("Üye", Bilgi(oturum.Uye.AdSoyad));
        layout.AddItem("Masa", Bilgi($"{oturum.Masa.MasaNo} ({oturum.Masa.Salon.Ad})"));
        layout.AddItem("Giriş", Bilgi($"{oturum.GirisZamani:dd.MM.yyyy HH:mm}"));
        layout.AddItem("Süre", Bilgi(SureMetni(oturum.Sure)));
        layout.AddItem("Paket", Bilgi(paket is null ? "-" : $"{paket.Ad} ({paket.TurAdi})"));
        layout.AddItem("Ücret", lblUcret);
        layout.AddItem("Ödeme", rdOdeme);

        Controls.Add(layout);
        Controls.Add(ArayuzYardimci.AltButonPaneli(btnVazgec, btnCikis));

        btnCikis.Click += (s, e) => CikisYap();
        btnVazgec.DialogResult = DialogResult.Cancel;
        CancelButton = btnVazgec;
        AcceptButton = btnCikis;   // Enter ile kaydet
    }

    private static LabelControl Bilgi(string metin) => new() { Text = metin };

    private static string SureMetni(TimeSpan sure) => $"{(int)sure.TotalHours} saat {sure.Minutes} dakika";

    private void CikisYap()
    {
        CikisSonucu? sonuc = null;
        bool basarili = Mesaj.Dene(() =>
            sonuc = _oturumService.CikisYap(_oturumId, (OdemeYontemi)rdOdeme.EditValue));

        if (!basarili || sonuc is null) return;

        Mesaj.Bilgi(
            $"{sonuc.UyeAdi} çıkış yaptı.\n\n" +
            $"Masa: {sonuc.MasaNo}\n" +
            $"Süre: {SureMetni(sonuc.Sure)}\n" +
            $"Paket türü: {sonuc.PaketTuru}\n" +
            $"Ücret: {(sonuc.Ucret > 0 ? sonuc.Ucret.ToString("c2") : "Ücretsiz")}");

        DialogResult = DialogResult.OK;
        Close();
    }
}