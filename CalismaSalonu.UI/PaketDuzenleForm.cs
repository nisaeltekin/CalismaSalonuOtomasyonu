using CalismaSalonu.Business;
using CalismaSalonu.Entities;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;

namespace CalismaSalonu.UI;

public class PaketDuzenleForm : XtraForm
{
    private const string Saatlik = "Saatlik";
    private const string Sureli = "Sureli";

    private readonly PaketService _paketService = new();
    private readonly AbonelikPaketi? _paket;   // düzenlemede dolu, yeni kayıtta null

    private readonly RadioGroup rdTur = new();
    private readonly TextEdit txtAd = new();
    private readonly SpinEdit spnFiyat = new();
    private readonly SpinEdit spnGun = new();
    private readonly TextEdit txtAciklama = new();
    private readonly LayoutControlItem fiyatItem;
    private readonly LayoutControlItem gunItem;
    private readonly SimpleButton btnKaydet = ArayuzYardimci.AnaButon("Kaydet");
    private readonly SimpleButton btnIptal = new() { Text = "İptal" };

    public PaketDuzenleForm(int? paketId = null)
    {
        if (paketId is int id)
            _paket = _paketService.Getir(id);

        ArayuzYardimci.DialogAyarla(this, _paket is null ? "Yeni Paket" : "Paket Düzenle", 480, 330);

        rdTur.Properties.Items.AddRange(new[]
        {
            new RadioGroupItem(Saatlik, "Saatlik (kullandıkça öde)"),
            new RadioGroupItem(Sureli, "Süreli (gün / hafta / ay)")
        });
        rdTur.Properties.Columns = 2;
        rdTur.EditValue = _paket is SaatlikPaket ? Saatlik : Sureli;
        rdTur.Enabled = _paket is null;   // paket türü sonradan değiştirilemez
        rdTur.EditValueChanged += (s, e) => TurDegisti();

        spnFiyat.Properties.IsFloatValue = true;
        spnFiyat.Properties.MinValue = 0;
        spnFiyat.Properties.MaxValue = 100_000;
        spnFiyat.Properties.Increment = 10;
        spnFiyat.Properties.DisplayFormat.FormatType = FormatType.Numeric;
        spnFiyat.Properties.DisplayFormat.FormatString = "c2";

        spnGun.Properties.IsFloatValue = false;
        spnGun.Properties.MinValue = 1;
        spnGun.Properties.MaxValue = 365;
        spnGun.Value = 30;

        var layout = new LayoutControl { Dock = DockStyle.Fill };
        var turItem = layout.AddItem("Tür", rdTur);
        turItem.SizeConstraintsType = SizeConstraintsType.Custom;
        turItem.MinSize = new Size(150, 36);
        turItem.MaxSize = new Size(0, 36);
        layout.AddItem("Paket adı", txtAd);
        fiyatItem = layout.AddItem("Fiyat", spnFiyat);
        gunItem = layout.AddItem("Gün sayısı", spnGun);
        layout.AddItem("Açıklama", txtAciklama);

        Controls.Add(layout);
        Controls.Add(ArayuzYardimci.AltButonPaneli(btnIptal, btnKaydet));

        btnKaydet.Click += (s, e) => Kaydet();
        btnIptal.DialogResult = DialogResult.Cancel;
        CancelButton = btnIptal;
        AcceptButton = btnKaydet;   // Enter ile kaydet

        if (_paket is not null)
            Doldur(_paket);
        TurDegisti();
    }

    private bool SureliSecili => (string)rdTur.EditValue == Sureli;

    private void TurDegisti()
    {
        gunItem.Visibility = SureliSecili ? LayoutVisibility.Always : LayoutVisibility.Never;
        fiyatItem.Text = SureliSecili ? "Fiyat" : "Saatlik ücret";
    }

    private void Doldur(AbonelikPaketi paket)
    {
        txtAd.Text = paket.Ad;
        spnFiyat.Value = paket.Fiyat;
        txtAciklama.Text = paket.Aciklama;
        if (paket is SureliPaket sureli)
            spnGun.Value = sureli.GunSayisi;
    }

    private void Kaydet()
    {
        bool basarili = Mesaj.Dene(() =>
        {
            // Yeni kayıtta seçilen türe göre doğru alt sınıf oluşturulur (çok biçimlilik)
            AbonelikPaketi paket = _paket ?? (SureliSecili ? new SureliPaket() : new SaatlikPaket());

            paket.Ad = txtAd.Text;
            paket.Fiyat = spnFiyat.Value;
            paket.Aciklama = string.IsNullOrWhiteSpace(txtAciklama.Text) ? null : txtAciklama.Text.Trim();
            if (paket is SureliPaket sureli)
                sureli.GunSayisi = (int)spnGun.Value;

            if (_paket is null)
                _paketService.Ekle(paket);
            else
                _paketService.Guncelle(paket);
        });

        if (basarili)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}