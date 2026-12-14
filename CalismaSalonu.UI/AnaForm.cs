using CalismaSalonu.Business;
using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Docking2010;
using DevExpress.XtraBars.Docking2010.Views.Tabbed;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using CalismaSalonu.DataAccess;

namespace CalismaSalonu.UI;

public class AnaForm : RibbonForm
{
    private readonly RibbonControl ribbon = new();
    private readonly RibbonStatusBar statusBar = new();
    private readonly DocumentManager documentManager = new();
    private readonly BarStaticItem lblKullanici = new();
    private readonly BarStaticItem lblSaat = new();
    private readonly System.Windows.Forms.Timer saatTimer = new() { Interval = 1000 };

    public AnaForm()
    {
        Text = "Çalışma Salonu Otomasyonu";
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

        // Açılan ekranlar sekme (tab) olarak görünür
        documentManager.MdiParent = this;
        documentManager.View = SekmeGorunumu();

        RibbonOlustur();
        DurumCubugunuOlustur();
        Shown += (s, e) => FormAc<SalonPlaniForm>(Ikonlar.SalonPlani);

        // Sekmeler arasında geçiş yapılınca açılan ekran verilerini yeniler
        MdiChildActivate += (s, e) => (ActiveMdiChild as IYenilenebilirForm)?.Yenile();
    }

    private void RibbonOlustur()
    {
        // ---- Salon ----
        var sayfaSalon = Sayfa("Salon");
        Grup(sayfaSalon, "Salon",
            Buton("Salon Planı", Ikonlar.SalonPlani, (s, e) => FormAc<SalonPlaniForm>(Ikonlar.SalonPlani)),
            Buton("Aktif Oturumlar", Ikonlar.AktifOturumlar, (s, e) => FormAc<AktifOturumlarForm>(Ikonlar.AktifOturumlar)));
        Grup(sayfaSalon, "Genel Bakış",
            Buton("Dashboard", Ikonlar.Dashboard, (s, e) => FormAc<DashboardForm>(Ikonlar.Dashboard)));

        // ---- Üyeler ----
        var sayfaUye = Sayfa("Üyeler");
        Grup(sayfaUye, "Üye İşlemleri",
            Buton("Üyeler", Ikonlar.Uyeler, (s, e) => FormAc<UyelerForm>(Ikonlar.Uyeler)),
            Buton("Rezervasyonlar", Ikonlar.Rezervasyonlar, (s, e) => FormAc<RezervasyonlarForm>(Ikonlar.Rezervasyonlar)));

        // ---- Raporlar ----
        var sayfaRapor = Sayfa("Raporlar");
        Grup(sayfaRapor, "Raporlar",
            Buton("Ödemeler", Ikonlar.Odemeler, (s, e) => FormAc<OdemelerForm>(Ikonlar.Odemeler)),
            Buton("Raporlar", Ikonlar.Raporlar, (s, e) => FormAc<RaporlarForm>(Ikonlar.Raporlar)));

        // ---- Yapay Zeka ----
        var sayfaAI = Sayfa("Asistan");
        Grup(sayfaAI, "Yapay Zeka",
            Buton("Salon Asistanı", Ikonlar.Asistan, (s, e) => FormAc<AsistanForm>(Ikonlar.Asistan)));

        // ---- Yönetim (sadece yönetici görür) ----
        var sayfaYonetim = Sayfa("Yönetim");
        Grup(sayfaYonetim, "Tanımlar",
            Buton("Paketler", Ikonlar.Paket, (s, e) => FormAc<PaketlerForm>(Ikonlar.Paket)),
            Buton("Salon ve Masalar", Ikonlar.Masa, (s, e) => FormAc<MasalarForm>(Ikonlar.Masa)),
            Buton("Personel", Ikonlar.Personel, (s, e) => FormAc<PersonelForm>(Ikonlar.Personel)));
        Grup(sayfaYonetim, "Örnek Veri",
            Buton("Örnek Veri Oluştur", Ikonlar.VeriEkle, (s, e) => OrnekVeriOlustur()),
            Buton("Örnek Veriyi Sil", Ikonlar.VeriSil, (s, e) => OrnekVeriSil()));
        sayfaYonetim.Visible = AktifKullanici.YoneticiMi;

        // ---- Oturum kapat ----
        Grup(sayfaSalon, "Hesap",
            Buton("Oturumu Kapat", Ikonlar.Cikis, (s, e) => OturumuKapat()));
    }

    private void DurumCubugunuOlustur()
    {
        var p = AktifKullanici.Personel;
        lblKullanici.Caption = p is null ? "" : $"👤 {p.AdSoyad} ({p.RolAciklamasi})";
        lblSaat.Alignment = BarItemLinkAlignment.Right;

        ribbon.Items.AddRange(new BarItem[] { lblKullanici, lblSaat });
        statusBar.ItemLinks.Add(lblKullanici);
        statusBar.ItemLinks.Add(lblSaat);

        saatTimer.Tick += (s, e) => lblSaat.Caption = DateTime.Now.ToString("dd MMMM yyyy dddd  HH:mm:ss");
        saatTimer.Start();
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

    /// <summary>
    /// Açılan ekranların sekmeleri: araç çubuğundaki butonlarla karışmasın diye
    /// sekmeler hafif mavi zeminli, seçili sekme beyaz ve kalın yazılı görünür.
    /// </summary>
    private static TabbedView SekmeGorunumu()
    {
        var gorunum = new TabbedView();
        var sekme = gorunum.AppearancePage;

        sekme.Header.BackColor = Color.FromArgb(228, 236, 246);
        sekme.Header.ForeColor = Color.FromArgb(70, 80, 95);

        sekme.HeaderHotTracked.BackColor = Color.FromArgb(210, 224, 242);
        sekme.HeaderHotTracked.ForeColor = Color.FromArgb(40, 50, 65);

        sekme.HeaderActive.BackColor = Color.White;
        sekme.HeaderActive.ForeColor = Color.FromArgb(24, 95, 165);
        sekme.HeaderActive.Font = new Font("Segoe UI", 9.75f, FontStyle.Bold);
        return gorunum;
    }

    /// <summary>
    /// Generic form açıcı: form zaten açıksa öne getirir, değilse yeni sekme olarak açar.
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
            xtra.IconOptions.SvgImage = ikon;   // sekmede ekranın ikonu görünür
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