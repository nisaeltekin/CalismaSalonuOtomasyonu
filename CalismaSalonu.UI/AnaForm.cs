using CalismaSalonu.Business;
using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Docking2010;
using DevExpress.XtraBars.Docking2010.Views.Tabbed;
using DevExpress.XtraBars.Ribbon;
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
        documentManager.View = new TabbedView();

        RibbonOlustur();
        DurumCubugunuOlustur();
        Shown += (s, e) => FormAc<SalonPlaniForm>();

        // Sekmeler arasında geçiş yapılınca açılan ekran verilerini yeniler
        MdiChildActivate += (s, e) => (ActiveMdiChild as IYenilenebilirForm)?.Yenile();
    }

    private void RibbonOlustur()
    {
        // ---- Salon ----
        var sayfaSalon = Sayfa("Salon");
        Grup(sayfaSalon, "Salon",
            Buton("Salon Planı", "svgimages/business objects/bo_dashboard.svg", (s, e) => FormAc<SalonPlaniForm>()),
            Buton("Aktif Oturumlar", "svgimages/business objects/bo_scheduler.svg", (s, e) => FormAc<AktifOturumlarForm>()));
        Grup(sayfaSalon, "Genel Bakış",
                        Buton("Dashboard", "svgimages/dashboards/chart.svg", (s, e) => FormAc<DashboardForm>()));

        // ---- Üyeler ----
        var sayfaUye = Sayfa("Üyeler");
        Grup(sayfaUye, "Üye İşlemleri",
            Buton("Üyeler", "svgimages/business objects/bo_customer.svg", (s, e) => FormAc<UyelerForm>()),
            Buton("Rezervasyonlar", "svgimages/business objects/bo_appointment.svg", (s, e) => FormAc<RezervasyonlarForm>()));

        // ---- Raporlar ----
        var sayfaRapor = Sayfa("Raporlar");
        Grup(sayfaRapor, "Raporlar",
            Buton("Ödemeler", "svgimages/business objects/bo_sale.svg", (s, e) => FormAc<OdemelerForm>()),
            Buton("Raporlar", "svgimages/business objects/bo_report.svg", (s, e) => FormAc<RaporlarForm>()));

        // ---- Yapay Zeka ----
        var sayfaAI = Sayfa("Asistan");
        Grup(sayfaAI, "Yapay Zeka",
            Buton("Salon Asistanı", "svgimages/business objects/bo_lead.svg", (s, e) => FormAc<AsistanForm>()));

        // ---- Yönetim (sadece yönetici görür) ----
        var sayfaYonetim = Sayfa("Yönetim");
        Grup(sayfaYonetim, "Tanımlar",
            Buton("Paketler", "svgimages/business objects/bo_product.svg", (s, e) => FormAc<PaketlerForm>()),
            Buton("Salon ve Masalar", "svgimages/business objects/bo_department.svg", (s, e) => FormAc<MasalarForm>()),
            Buton("Personel", "svgimages/business objects/bo_employee.svg", (s, e) => FormAc<PersonelForm>()));
        Grup(sayfaYonetim, "Örnek Veri",
    Buton("Örnek Veri Oluştur", "svgimages/actions/add.svg", (s, e) => OrnekVeriOlustur()),
    Buton("Örnek Veriyi Sil", "svgimages/actions/trash.svg", (s, e) => OrnekVeriSil()));
        sayfaYonetim.Visible = AktifKullanici.YoneticiMi;

        // ---- Oturum kapat ----
        Grup(sayfaSalon, "Hesap",
            Buton("Oturumu Kapat", "svgimages/actions/close.svg", (s, e) => OturumuKapat()));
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

    private BarButtonItem Buton(string baslik, string svgYolu, ItemClickEventHandler tiklaninca)
    {
        var buton = new BarButtonItem(ribbon.Manager, baslik)
        {
            RibbonStyle = RibbonItemStyles.Large
        };
        buton.ImageOptions.SvgImage = SvgGetir(svgYolu);
        buton.ItemClick += tiklaninca;
        return buton;
    }

    /// <summary>DevExpress'in hazır ikon kütüphanesinden SVG ikon getirir; bulunamazsa ikonsuz devam eder.</summary>
    private static SvgImage? SvgGetir(string yol)
    {
        try { return DevExpress.Images.ImageResourceCache.Default.GetSvgImage(yol); }
        catch { return null; }
    }

    /// <summary>
    /// Generic form açıcı: form zaten açıksa öne getirir, değilse yeni sekme olarak açar.
    /// </summary>
    public void FormAc<T>() where T : Form, new()
    {
        var acik = MdiChildren.OfType<T>().FirstOrDefault();
        if (acik is not null)
        {
            acik.Activate();
            return;
        }
        var form = new T { MdiParent = this };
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