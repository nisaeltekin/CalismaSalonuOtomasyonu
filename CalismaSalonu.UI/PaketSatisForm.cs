using CalismaSalonu.Business;
using CalismaSalonu.Entities;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;

namespace CalismaSalonu.UI;

public class PaketSatisForm : XtraForm
{
    private readonly UyeService _uyeService = new();
    private readonly PaketService _paketService = new();
    private readonly int _uyeId;
    private readonly string _uyeAdi;

    private readonly LookUpEdit lkpPaket = new();
    private readonly RadioGroup rdOdeme = new();
    private readonly LabelControl lblBilgi = new();
    private readonly LabelControl lblMevcut = new();
    private readonly SimpleButton btnSat = ArayuzYardimci.AnaButon("Satışı Tamamla");
    private readonly SimpleButton btnIptal = new() { Text = "İptal" };

    public PaketSatisForm(int uyeId, string uyeAdi)
    {
        _uyeId = uyeId;
        _uyeAdi = uyeAdi;
        ArayuzYardimci.DialogAyarla(this, $"Paket Satışı - {uyeAdi}", 520, 330);

        // Paket seçimi (açılır liste)
        lkpPaket.Properties.DataSource = _paketService.Listele();
        lkpPaket.Properties.DisplayMember = nameof(AbonelikPaketi.Ad);
        lkpPaket.Properties.ValueMember = nameof(AbonelikPaketi.Id);
        lkpPaket.Properties.NullText = "Paket seçin...";
        lkpPaket.Properties.Columns.Add(new LookUpColumnInfo(nameof(AbonelikPaketi.Ad), "Paket"));
        lkpPaket.Properties.Columns.Add(new LookUpColumnInfo(nameof(AbonelikPaketi.TurAdi), "Tür"));
        lkpPaket.Properties.Columns.Add(new LookUpColumnInfo(nameof(AbonelikPaketi.Fiyat), "Fiyat")
        {
            FormatType = FormatType.Numeric,
            FormatString = "c2"
        });
        lkpPaket.EditValueChanged += (s, e) => BilgiGuncelle();

        // Ödeme yöntemi: yan yana 3 seçenek
        rdOdeme.Properties.Items.AddRange(new[]
        {
            new RadioGroupItem(OdemeYontemi.Nakit, "Nakit"),
            new RadioGroupItem(OdemeYontemi.KrediKarti, "Kredi Kartı"),
            new RadioGroupItem(OdemeYontemi.Havale, "Havale")
        });
        rdOdeme.Properties.Columns = 3;
        rdOdeme.EditValue = OdemeYontemi.Nakit;

        lblBilgi.AutoSizeMode = LabelAutoSizeMode.Vertical;
        lblMevcut.AutoSizeMode = LabelAutoSizeMode.Vertical;
        lblMevcut.Appearance.ForeColor = Color.DimGray;
        lblMevcut.Text = MevcutAbonelikMetni();

        var layout = new LayoutControl { Dock = DockStyle.Fill };
        layout.AddItem("Mevcut paket", lblMevcut);
        layout.AddItem("Yeni paket", lkpPaket);

        var odemeItem = layout.AddItem("Ödeme", rdOdeme);
        odemeItem.SizeConstraintsType = SizeConstraintsType.Custom;
        odemeItem.MinSize = new Size(150, 36);
        odemeItem.MaxSize = new Size(0, 36);

        layout.AddItem("Bilgi", lblBilgi);
        layout.Root.AddItem(new EmptySpaceItem());   // kalan boşluğu doldurur, kutular uzamaz

        Controls.Add(layout);
        Controls.Add(ArayuzYardimci.AltButonPaneli(btnIptal, btnSat));

        btnSat.Click += (s, e) => Sat();
        btnIptal.DialogResult = DialogResult.Cancel;
        CancelButton = btnIptal;
        AcceptButton = btnSat;   // Enter ile kaydet
    }

    private string MevcutAbonelikMetni()
    {
        var devamEdenler = _uyeService.DevamEdenAbonelikler(_uyeId);
        if (devamEdenler.Count == 0)
            return "Geçerli paketi yok.";

        return string.Join("\n", devamEdenler.Select(a =>
            a.BitisTarihi is null ? $"• {a.Paket.Ad} (süresiz)"
            : a.IlkGirisBekleniyor ? $"• {a.Paket.Ad} (henüz başlamadı, ilk girişte başlayacak)"
            : $"• {a.Paket.Ad} → {a.BitisTarihi:dd.MM.yyyy HH:mm} tarihine kadar"));
    }

    private void BilgiGuncelle()
    {
        if (lkpPaket.GetSelectedDataRow() is not AbonelikPaketi paket)
        {
            lblBilgi.Text = string.Empty;
            return;
        }

        if (paket is SaatlikPaket)
        {
            lblBilgi.Text = $"Saatlik ücret: {paket.Fiyat:c2}\nŞimdi ödeme alınmaz; ücret her çıkışta otomatik hesaplanır.";
            rdOdeme.Enabled = false;
        }
        else
        {
            lblBilgi.Text = $"Tutar: {paket.Fiyat:c2}\n" +
                            "Süre, üyenin masaya ilk oturduğu anda başlar (o günden itibaren " +
                            $"{((SureliPaket)paket).GunSayisi} gün, son gün 23:59'a kadar).";
            rdOdeme.Enabled = true;
        }
    }

    private void Sat()
    {
        if (lkpPaket.GetSelectedDataRow() is not AbonelikPaketi yeniPaket)
        {
            Mesaj.Uyari("Lütfen bir paket seçin.");
            return;
        }

        // Devam eden bir paketi varsa önce kullanıcıya sor
        bool mevcutPaketiDegistir = false;
        List<UyeAbonelik> devamEdenler = new();
        if (!Mesaj.Dene(() => devamEdenler = _uyeService.DevamEdenAbonelikler(_uyeId)))
            return;

        if (devamEdenler.Count > 0)
        {
            var eski = devamEdenler.OrderByDescending(a => a.BaslangicTarihi).First();
            var gecerlilik = eski.BitisTarihi is null ? "süresiz"
                : eski.IlkGirisBekleniyor ? "henüz kullanılmadı"
                : $"{eski.BitisTarihi:dd.MM.yyyy HH:mm} tarihine kadar geçerli";

            bool onay = Mesaj.Onay(
                $"{_uyeAdi} adlı üyeye {eski.BaslangicTarihi:dd.MM.yyyy} tarihinde \"{eski.Paket.Ad}\" paketini satmıştınız ({gecerlilik}).\n\n" +
                $"Şu anda \"{yeniPaket.Ad}\" paketini seçiyorsunuz.\n" +
                "Paketi değiştirmek istediğinize emin misiniz?\n\n" +
                "Not: Eski paket şu andan itibaren sona erer ve ödenen ücret iade edilmez.");
            if (!onay) return;

            mevcutPaketiDegistir = true;
        }

        bool basarili = Mesaj.Dene(() =>
        {
            var abonelik = _uyeService.PaketSat(_uyeId, yeniPaket.Id, (OdemeYontemi)rdOdeme.EditValue, mevcutPaketiDegistir);

            var mesaj = abonelik.OdenenTutar > 0
                ? $"Satış tamamlandı.\nTahsil edilen: {abonelik.OdenenTutar:c2}\n" +
                  (abonelik.IlkGirisBekleniyor
                      ? "Paket süresi üyenin masaya ilk oturduğu anda başlayacak."
                      : $"Bitiş: {abonelik.BitisTarihi:dd.MM.yyyy HH:mm}")
                : "Saatlik kullanım kaydı oluşturuldu.";
            if (_uyeService.SonOturumNotu is { } oturumNotu)
                mesaj += "\n\n" + oturumNotu;   // üye salondaysa masasındaki değişiklik
            Mesaj.Bilgi(mesaj);
        });

        if (basarili)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}