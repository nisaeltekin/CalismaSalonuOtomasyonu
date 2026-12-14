using CalismaSalonu.Business;
using CalismaSalonu.Entities;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;

namespace CalismaSalonu.UI;

/// <summary>Yeni üye ekleme ve mevcut üyeyi düzenleme penceresi.</summary>
public class UyeDuzenleForm : XtraForm
{
    private readonly UyeService _uyeService = new();
    private readonly Uye _uye;
    private readonly bool _yeniKayit;

    /// <summary>Kayıt başarılı olursa üyenin Id'si (yeni üyelerde veritabanının verdiği Id).</summary>
    public int? KaydedilenUyeId { get; private set; }
    public string KaydedilenUyeAdi => _uye.AdSoyad;

    private readonly TextEdit txtAd = new();
    private readonly TextEdit txtSoyad = new();
    private readonly TextEdit txtTc = new();
    private readonly TextEdit txtTelefon = new();
    private readonly TextEdit txtEposta = new();
    private readonly TextEdit txtOkulBolum = new();
    private readonly DateEdit dtDogum = new();
    private readonly MemoEdit memoNotlar = new();
    private readonly SimpleButton btnKaydet = new() { Text = "Kaydet", Size = new Size(120, 36) };
    private readonly SimpleButton btnIptal = new() { Text = "İptal", Size = new Size(120, 36) };

    public UyeDuzenleForm(int? uyeId = null)
    {
        _yeniKayit = uyeId is null;
        _uye = _yeniKayit ? new Uye() : _uyeService.Getir(uyeId!.Value);

        Text = _yeniKayit ? "Yeni Üye" : "Üye Düzenle";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(480, 480);

        AlanlariHazirla();
        Controls.Add(FormAlaniOlustur());   // önce Fill
        Controls.Add(AltPanelOlustur());    // sonra Bottom

        btnKaydet.Click += (s, e) => Kaydet();
        btnIptal.DialogResult = DialogResult.Cancel;
        CancelButton = btnIptal;
        AcceptButton = btnKaydet;   // Enter ile kaydet

        if (!_yeniKayit)
            Doldur();
    }

    private void AlanlariHazirla()
    {
        IpucuVer(txtTc, "11 haneli");
        txtTc.Properties.MaxLength = 11;

        IpucuVer(txtTelefon, "05xx xxx xx xx");
        txtTelefon.Properties.MaxLength = 15;

        IpucuVer(txtEposta, "ornek@mail.com");

        // Doğum tarihi isteğe bağlı: boş başlasın
        dtDogum.Properties.AllowNullInput = DefaultBoolean.True;
        dtDogum.Properties.NullText = string.Empty;
        dtDogum.Properties.MaxValue = DateTime.Today;
        dtDogum.EditValue = null;

        memoNotlar.Properties.ScrollBars = ScrollBars.Vertical;
    }

    private static void IpucuVer(TextEdit kutu, string ipucu)
    {
        kutu.Properties.NullValuePrompt = ipucu;
        kutu.Properties.NullValuePromptShowForEmptyValue = true;
    }

    private LayoutControl FormAlaniOlustur()
    {
        var layout = new LayoutControl { Dock = DockStyle.Fill };

        layout.AddItem("Ad *", txtAd);
        layout.AddItem("Soyad *", txtSoyad);
        layout.AddItem("TC Kimlik No *", txtTc);
        layout.AddItem("Telefon *", txtTelefon);
        layout.AddItem("E-posta", txtEposta);
        layout.AddItem("Doğum Tarihi", dtDogum);
        layout.AddItem("Okul / Bölüm", txtOkulBolum);

        // Notlar kutusu sabit yükseklikte olsun, formu kaplamasın
        var notItem = layout.AddItem("Notlar", memoNotlar);
        notItem.SizeConstraintsType = SizeConstraintsType.Custom;
        notItem.MinSize = new Size(150, 90);
        notItem.MaxSize = new Size(0, 90);

        var lblZorunlu = new LabelControl { Text = "* ile işaretli alanlar zorunludur." };
        lblZorunlu.Appearance.ForeColor = Color.Gray;
        layout.AddItem(string.Empty, lblZorunlu).TextVisible = false;

        return layout;
    }

    private FlowLayoutPanel AltPanelOlustur()
    {
        btnKaydet.Appearance.Font = new Font(AppearanceObject.DefaultFont, FontStyle.Bold);
        btnIptal.Margin = new Padding(8, 0, 0, 0);

        // Sağdan sola dizilir: İptal en sağda, Kaydet onun solunda
        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 60,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(12, 12, 12, 0),
            BackColor = Color.Transparent
        };
        panel.Controls.Add(btnIptal);
        panel.Controls.Add(btnKaydet);
        return panel;
    }

    private void Doldur()
    {
        txtAd.Text = _uye.Ad;
        txtSoyad.Text = _uye.Soyad;
        txtTc.Text = _uye.TcKimlikNo;
        txtTelefon.Text = _uye.Telefon;
        txtEposta.Text = _uye.Eposta;
        txtOkulBolum.Text = _uye.OkulBolum;
        dtDogum.EditValue = _uye.DogumTarihi;
        memoNotlar.Text = _uye.Notlar;
    }

    private void Kaydet()
    {
        // Property set blokları doğrulama yapar; hatalı alan varsa ArgumentException fırlar,
        // Mesaj.Dene bunu yakalayıp kullanıcıya uyarı olarak gösterir.
        bool basarili = Mesaj.Dene(() =>
        {
            _uye.Ad = txtAd.Text;
            _uye.Soyad = txtSoyad.Text;
            _uye.TcKimlikNo = txtTc.Text.Trim();
            _uye.Telefon = txtTelefon.Text;
            _uye.Eposta = txtEposta.Text;
            _uye.OkulBolum = string.IsNullOrWhiteSpace(txtOkulBolum.Text) ? null : txtOkulBolum.Text.Trim();
            _uye.DogumTarihi = dtDogum.EditValue as DateTime?;
            _uye.Notlar = string.IsNullOrWhiteSpace(memoNotlar.Text) ? null : memoNotlar.Text.Trim();

            if (_yeniKayit)
                _uyeService.Ekle(_uye);
            else
                _uyeService.Guncelle(_uye);
        });

        if (basarili)
        {
            KaydedilenUyeId = _uye.Id;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}