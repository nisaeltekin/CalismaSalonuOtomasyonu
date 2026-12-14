using CalismaSalonu.Business;
using CalismaSalonu.DataAccess;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Docking2010;
using DevExpress.XtraBars.Docking2010.Views.Tabbed;
using DevExpress.XtraBars.Helpers;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;

namespace CalismaSalonu.UI;

public class AnaForm : RibbonForm
{
    private readonly RibbonControl ribbon = new();
    private readonly RibbonStatusBar statusBar = new();
    private readonly DocumentManager documentManager = new();
    private readonly BarStaticItem lblKullanici = new();
    private readonly BarStaticItem lblDoluluk = new();
    private readonly BarStaticItem lblAsistan = new();
    private readonly BarStaticItem lblSaat = new();
    private readonly System.Windows.Forms.Timer saatTimer = new() { Interval = 1000 };
    private readonly System.Windows.Forms.Timer durumTimer = new() { Interval = 30_000 };
    private readonly IYapayZekaServisi _ai = new OllamaServisi();

    /// <summary>Ekran türü → ribbon butonu (açık olan ekranın butonu seçili görünür).</summary>
    private readonly Dictionary<Type, BarButtonItem> _ekranButonlari = new();

    public AnaForm()
    {
        Text = "Odak";
        IconOptions.SvgImage = Ikonlar.Logo;
        WindowState = FormWindowState.Maximized;
        IsMdiContainer = true;

        ribbon.RibbonStyle = RibbonControlStyle.Office2019;
        ribbon.ShowApplicationButton = DefaultBoolean.False;
        ribbon.ToolbarLocation = RibbonQuickAccessToolbarLocation.Hidden;
        statusBar.Ribbon = ribbon;
        Ribbon = ribbon;
        StatusBar = statusBar;
        Controls.Add(statusBar);
        Controls.Add(ribbon);

        // Ekranlar arka planda açık kalır ama sekme başlıkları gizlenir; geçiş ribbon'dan yapılır
        documentManager.MdiParent = this;
        documentManager.View = new TabbedView
        {
            DocumentGroupProperties = { ShowTabHeader = false }
        };

        RibbonOlustur();
        SagUstButonlariOlustur();
        DurumCubugunuOlustur();
        Shown += (s, e) => EkranAc<SalonPlaniForm>();

        // Başka ekrana geçilince o ekranın verisi yenilenir ve ribbon'daki butonu seçili görünür
        MdiChildActivate += (s, e) =>
        {
            (ActiveMdiChild as IYenilenebilirForm)?.Yenile();
            AktifEkraniIsaretle();
        };

        // Seçilen tema bir sonraki açılış için kaydedilir
        UserLookAndFeel.Default.StyleChanged += (s, e) => TemaAyarlari.Kaydet();
    }

    private void RibbonOlustur()
    {
        // ---- Salon ----
        var sayfaSalon = Sayfa("Salon");
        Grup(sayfaSalon, "Salon",
            EkranButonu<SalonPlaniForm>("Salon Planı", Ikonlar.SalonPlani),
            EkranButonu<AktifOturumlarForm>("Aktif Oturumlar", Ikonlar.AktifOturumlar));
        Grup(sayfaSalon, "Genel Bakış",
            EkranButonu<DashboardForm>("Dashboard", Ikonlar.Dashboard));

        // ---- Üyeler ----
        var sayfaUye = Sayfa("Üyeler");
        Grup(sayfaUye, "Üye İşlemleri",
            EkranButonu<UyelerForm>("Üyeler", Ikonlar.Uyeler),
            EkranButonu<RezervasyonlarForm>("Rezervasyonlar", Ikonlar.Rezervasyonlar));

        // ---- Raporlar ----
        var sayfaRapor = Sayfa("Raporlar");
        Grup(sayfaRapor, "Raporlar",
            EkranButonu<OdemelerForm>("Ödemeler", Ikonlar.Odemeler),
            EkranButonu<RaporlarForm>("Raporlar", Ikonlar.Raporlar));

        // ---- Yapay Zeka ----
        var sayfaAI = Sayfa("Asistan");
        Grup(sayfaAI, "Yapay Zeka",
            EkranButonu<AsistanForm>("Salon Asistanı", Ikonlar.Asistan));

        // ---- Yönetim (sadece yönetici görür) ----
        var sayfaYonetim = Sayfa("Yönetim");
        Grup(sayfaYonetim, "Tanımlar",
            EkranButonu<PaketlerForm>("Paketler", Ikonlar.Paket),
            EkranButonu<MasalarForm>("Salon ve Masalar", Ikonlar.Masa),
            EkranButonu<PersonelForm>("Personel", Ikonlar.Personel));
        Grup(sayfaYonetim, "Örnek Veri",
            Buton("Örnek Veri Oluştur", Ikonlar.VeriEkle, (s, e) => OrnekVeriOlustur()),
            Buton("Örnek Veriyi Sil", Ikonlar.VeriSil, (s, e) => OrnekVeriSil()));
        sayfaYonetim.Visible = AktifKullanici.YoneticiMi;

        // ---- Oturum kapat ----
        Grup(sayfaSalon, "Hesap",
            Buton("Oturumu Kapat", Ikonlar.Cikis, (s, e) => OturumuKapat()));
    }

    /// <summary>Ribbon sekmelerinin sağ tarafı: tema, renk paleti ve hakkında.</summary>
    private void SagUstButonlariOlustur()
    {
        var tema = new SkinDropDownButtonItem { Caption = "Tema" };
        var palet = new SkinPaletteDropDownButtonItem { Caption = "Renk paleti" };
        var hakkinda = new BarButtonItem(ribbon.Manager, "Hakkında")
        {
            PaintStyle = BarItemPaintStyle.CaptionGlyph
        };
        hakkinda.ImageOptions.SvgImage = Ikonlar.Bilgi;
        hakkinda.ItemClick += (s, e) =>
        {
            using var form = new HakkindaForm();
            form.ShowDialog(this);
        };

        ribbon.Items.AddRange(new BarItem[] { tema, palet, hakkinda });
        ribbon.PageHeaderItemLinks.Add(tema);
        ribbon.PageHeaderItemLinks.Add(palet);
        ribbon.PageHeaderItemLinks.Add(hakkinda);
    }

    private void DurumCubugunuOlustur()
    {
        var p = AktifKullanici.Personel;
        lblKullanici.Caption = p is null ? "" : $"👤 {p.AdSoyad} ({p.RolAciklamasi})";
        lblSaat.Alignment = BarItemLinkAlignment.Right;

        ribbon.Items.AddRange(new BarItem[] { lblKullanici, lblDoluluk, lblAsistan, lblSaat });
        statusBar.ItemLinks.Add(lblKullanici);
        statusBar.ItemLinks.Add(lblDoluluk, true);
        statusBar.ItemLinks.Add(lblAsistan, true);
        statusBar.ItemLinks.Add(lblSaat);

        saatTimer.Tick += (s, e) => lblSaat.Caption = DateTime.Now.ToString("dd MMMM yyyy dddd  HH:mm:ss");
        saatTimer.Start();

        Shown += async (s, e) => await DurumuGuncelleAsync();
        durumTimer.Tick += async (s, e) => await DurumuGuncelleAsync();
        durumTimer.Start();
    }

    /// <summary>Durum çubuğundaki doluluk ve yapay zeka durumunu günceller (30 saniyede bir).</summary>
    private async Task DurumuGuncelleAsync()
    {
        try
        {
            int toplam = new MasaService().TumMasalar().Count;
            int dolu = new OturumService().AktifOturumlar().Count;
            int oran = toplam == 0 ? 0 : 100 * dolu / toplam;
            lblDoluluk.Caption = $"Dolu: {dolu} / {toplam} masa (%{oran})";
        }
        catch
        {
            lblDoluluk.Caption = "Doluluk bilinmiyor";
        }

        bool hazir = await _ai.HazirMiAsync();
        if (IsDisposed) return;
        lblAsistan.Caption = hazir ? "● Asistan hazır" : "● Asistan kapalı (Ollama açık değil)";
        lblAsistan.ItemAppearance.Normal.ForeColor = hazir ? Color.FromArgb(59, 109, 17) : Color.FromArgb(163, 45, 45);
    }

    // ---------- Klavye kısayolları ----------

    /// <summary>F5: açık ekranı yeniler. Ctrl+N: açık ekranda yeni kayıt.</summary>
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.F5 when ActiveMdiChild is IYenilenebilirForm ekran:
                ekran.Yenile();
                return true;
            case Keys.Control | Keys.N when ActiveMdiChild is IYeniKayitEkrani ekran:
                ekran.YeniKayit();
                return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    // ---------- Yardımcı metotlar ----------

    private RibbonPage Sayfa(string baslik)
    {
        var sayfa = new RibbonPage(baslik);
        ribbon.Pages.Add(sayfa);
        return sayfa;
    }

    private static void Grup(RibbonPage sayfa, string baslik, params BarButtonItem[] butonlar)
    {
        var grup = new RibbonPageGroup(baslik) { AllowTextClipping = false };
        foreach (var b in butonlar)
            grup.ItemLinks.Add(b);
        sayfa.Groups.Add(grup);
    }

    private BarButtonItem Buton(string baslik, SvgImage ikon, ItemClickEventHandler tiklaninca)
    {
        var buton = new BarButtonItem(ribbon.Manager, baslik)
        {
            RibbonStyle = RibbonItemStyles.Large
        };
        buton.ImageOptions.SvgImage = ikon;
        buton.ImageOptions.SvgImageSize = new Size(32, 32);
        buton.ItemClick += tiklaninca;
        return buton;
    }

    /// <summary>Bir ekranı açan ribbon butonu. Ekran açıkken buton seçili (basılı) görünür.</summary>
    private BarButtonItem EkranButonu<T>(string baslik, SvgImage ikon) where T : Form, new()
    {
        var buton = Buton(baslik, ikon, (s, e) => EkranAc<T>());
        buton.ButtonStyle = BarButtonStyle.Check;
        _ekranButonlari[typeof(T)] = buton;
        return buton;
    }

    private void EkranAc<T>() where T : Form, new()
    {
        var ikon = _ekranButonlari.TryGetValue(typeof(T), out var buton) ? buton.ImageOptions.SvgImage : null;
        FormAc<T>(ikon);
        AktifEkraniIsaretle();
    }

    private void AktifEkraniIsaretle()
    {
        var aktifTur = ActiveMdiChild?.GetType();
        foreach (var (tur, buton) in _ekranButonlari)
            buton.Down = tur == aktifTur;
    }

    /// <summary>
    /// Generic form açıcı: form zaten açıksa öne getirir, değilse yeni olarak açar.
    /// </summary>
    public void FormAc<T>(SvgImage? ikon = null) where T : Form, new()
    {
        var acik = MdiChildren.OfType<T>().FirstOrDefault();
        if (acik is not null)
        {
            acik.Activate();
            return;
        }
        var form = new T { MdiParent = this };
        if (ikon is not null && form is XtraForm xtra)
            xtra.IconOptions.SvgImage = ikon;
        form.Show();
    }

    private void OrnekVeriOlustur()
    {
        if (!Mesaj.Onay($"Son {OrnekVeriService.GunSayisi} güne ait {OrnekVeriService.UyeSayisi} örnek üye; " +
                        "oturum, ödeme ve rezervasyonlarıyla birlikte oluşturulacak.\n\nDevam edilsin mi?"))
            return;

        OrnekVeriSonucu? sonuc = null;
        Cursor = Cursors.WaitCursor;
        try { Mesaj.Dene(() => sonuc = new OrnekVeriService().Olustur()); }
        finally { Cursor = Cursors.Default; }
        if (sonuc is null) return;

        AcikEkranlariYenile();
        Mesaj.Bilgi($"Örnek veri oluşturuldu:\n\n" +
                    $"• {sonuc.UyeSayisi} üye\n" +
                    $"• {sonuc.OturumSayisi} oturum\n" +
                    $"• {sonuc.OdemeSayisi} ödeme (toplam {sonuc.ToplamGelir:c0})\n" +
                    $"• {sonuc.RezervasyonSayisi} rezervasyon");
    }

    private void OrnekVeriSil()
    {
        if (!Mesaj.Onay("Notunda \"Örnek veri\" yazan bütün üyeler; oturum, ödeme, paket ve rezervasyonlarıyla " +
                        "birlikte kalıcı olarak silinecek. Elle eklediğiniz kayıtlar etkilenmez.\n\nDevam edilsin mi?"))
            return;

        int silinen = 0;
        if (Mesaj.Dene(() => silinen = new OrnekVeriService().Sil()))
        {
            AcikEkranlariYenile();
            Mesaj.Bilgi($"{silinen} örnek üye ve bağlı kayıtları silindi.");
        }
    }

    private void AcikEkranlariYenile()
    {
        foreach (var form in MdiChildren.OfType<IYenilenebilirForm>())
            form.Yenile();
    }

    private void OturumuKapat()
    {
        if (!Mesaj.Onay("Oturumu kapatmak istediğinize emin misiniz?"))
            return;
        AktifKullanici.CikisYap();
        Application.Restart();
    }
}