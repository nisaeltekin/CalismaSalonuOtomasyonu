using CalismaSalonu.Business;
using CalismaSalonu.Entities;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace CalismaSalonu.UI;

/// <summary>
/// Salon asistanı: solda sohbet, sağda doğal dille oluşturulan işlem kartı ve paket danışmanı.
/// </summary>
public class AsistanForm : XtraForm, IYenilenebilirForm
{
    private readonly IYapayZekaServisi _ai = new OllamaServisi();
    private readonly SalonAsistani _asistan;
    private readonly IslemAsistani _islemAsistani;
    private readonly PaketDanismani _danisman;
    private readonly List<SohbetMesaji> _gecmis = new();
    private IslemPlani? _plan;
    private int _masaSirasi;
    private bool _mesgul;

    // Sohbet
    private readonly MemoEdit memoSohbet = new();
    private readonly TextEdit txtSoru = new();
    private readonly SimpleButton btnGonder = ArayuzYardimci.AnaButon("Gönder");
    private readonly MarqueeProgressBarControl yukleniyor = new() { Visible = false };

    // İşlem kartı
    private readonly LabelControl lblIslem = new();
    private readonly SimpleButton btnOnayla = ArayuzYardimci.AnaButon("Onayla");
    private readonly SimpleButton btnBaskaMasa = new() { Text = "Başka masa" };
    private readonly SimpleButton btnVazgec = new() { Text = "Vazgeç" };

    // Paket danışmanı
    private readonly LookUpEdit lkpUye = new();
    private readonly SimpleButton btnHesapla = new() { Text = "Hesapla" };
    private readonly LabelControl lblPaketTablo = new();
    private readonly LabelControl lblPaketYorum = new();

    public AsistanForm()
    {
        Text = "Salon Asistanı";

        _asistan = new SalonAsistani(_ai);
        _islemAsistani = new IslemAsistani(_ai);
        _danisman = new PaketDanismani(_ai);

        // Önce kenara yapışanlar, en son Fill
        Controls.Add(SagPanel());
        var sohbet = SohbetPaneli();
        Controls.Add(sohbet);
        sohbet.BringToFront();

        Load += (s, e) =>
        {
            _ = ModeliIsitAsync();
            Yenile();
            KartiGoster();
            Yaz("Asistan", "Merhaba! Salonla ilgili soru sorabilir ya da \"Ali Yılmaz'a yarın 14-18 arası " +
                           "sessiz salonda cam kenarı masa ayır\" gibi işlem isteyebilirsiniz.");
        };
    }

    /// <summary>Model belleğe yüklensin diye arka planda küçük bir istek gönderir; ilk soru beklemez.</summary>
    private async Task ModeliIsitAsync()
    {
        try
        {
            await _ai.GonderAsync(new[] { new SohbetMesaji("user", "Sadece 'tamam' yaz.") });
        }
        catch
        {
            // Ollama kapalıysa burada uyarmayız; ilk gerçek soruda zaten mesaj gösterilir.
        }
    }

    // ---------- Arayüz ----------

    private Control SohbetPaneli()
    {
        var panel = new PanelControl { Dock = DockStyle.Fill, Padding = new Padding(8) };

        // Örnek mesajlar tek bir butonun menüsünde durur (ekranda kalabalık yapmasın)
        var hizli = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42, BackColor = Color.Transparent, WrapContents = false };
        var btnOrnekler = ArayuzYardimci.MetinliButon("Örnek mesajlar  ▾", Ikonlar.OrnekMetin, () => { }, 170);
        var menu = OrnekMesajMenusu();
        btnOrnekler.Click += (s, e) => menu.Show(btnOrnekler, new Point(0, btnOrnekler.Height));
        var lblIpucu = new LabelControl
        {
            Text = "Soru sorabilir ya da \"... için yarın 14-18 arası masa ayır\" gibi işlem isteyebilirsiniz.",
            Margin = new Padding(8, 10, 0, 0)
        };
        lblIpucu.Appearance.ForeColor = Color.Gray;
        hizli.Controls.Add(btnOrnekler);
        hizli.Controls.Add(lblIpucu);

        var alt = new PanelControl { Dock = DockStyle.Bottom, Height = 40, BorderStyle = BorderStyles.NoBorder };
        txtSoru.Dock = DockStyle.Fill;
        txtSoru.Properties.Appearance.Font = new Font("Segoe UI", 11f);
        txtSoru.Properties.NullValuePrompt = "Bir soru sorun ya da işlem isteyin...";
        txtSoru.Properties.NullValuePromptShowForEmptyValue = true;
        txtSoru.KeyDown += async (s, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            await GonderAsync();
        };
        btnGonder.Dock = DockStyle.Right;
        btnGonder.Width = 110;
        btnGonder.Click += async (s, e) => await GonderAsync();
        alt.Controls.Add(btnGonder);
        alt.Controls.Add(txtSoru);
        txtSoru.BringToFront();

        yukleniyor.Dock = DockStyle.Bottom;
        yukleniyor.Height = 6;

        memoSohbet.Dock = DockStyle.Fill;
        memoSohbet.Properties.ReadOnly = true;
        memoSohbet.Properties.Appearance.Font = new Font("Segoe UI", 10.5f);
        memoSohbet.Properties.ScrollBars = ScrollBars.Vertical;

        panel.Controls.Add(hizli);
        panel.Controls.Add(alt);
        panel.Controls.Add(yukleniyor);
        panel.Controls.Add(memoSohbet);
        memoSohbet.BringToFront();
        return panel;
    }

    private Control SagPanel()
    {
        const int genislik = 440;
        var panel = new PanelControl { Dock = DockStyle.Right, Width = genislik, Padding = new Padding(8) };

        // İşlem kartı
        var grpIslem = new GroupControl { Text = "İşlem kartı", Dock = DockStyle.Top, Height = 230 };
        lblIslem.Location = new Point(14, 38);
        lblIslem.AutoSizeMode = LabelAutoSizeMode.Vertical;
        lblIslem.Width = genislik - 50;
        lblIslem.Appearance.Font = new Font("Segoe UI", 10.5f);

        btnOnayla.SetBounds(14, 182, 120, 34);
        btnBaskaMasa.SetBounds(142, 182, 120, 34);
        btnVazgec.SetBounds(270, 182, 100, 34);
        btnOnayla.Click += (s, e) => Onayla();
        btnBaskaMasa.Click += (s, e) =>
        {
            if (_plan is null) return;
            _masaSirasi = (_masaSirasi + 1) % _plan.UygunMasalar.Count;
            KartiGoster();
        };
        btnVazgec.Click += (s, e) => { _plan = null; KartiGoster(); };
        grpIslem.Controls.AddRange(new Control[] { lblIslem, btnOnayla, btnBaskaMasa, btnVazgec });

        // Paket danışmanı
        var grpPaket = new GroupControl { Text = "Paket danışmanı", Dock = DockStyle.Fill };
        lkpUye.SetBounds(14, 38, 280, 30);
        lkpUye.Properties.DisplayMember = nameof(Uye.AdSoyad);
        lkpUye.Properties.ValueMember = nameof(Uye.Id);
        lkpUye.Properties.Columns.Add(new LookUpColumnInfo(nameof(Uye.AdSoyad), "Üye"));
        lkpUye.Properties.ShowHeader = false;
        lkpUye.Properties.NullText = "Üye seçin";

        btnHesapla.SetBounds(302, 37, 110, 30);
        btnHesapla.Click += async (s, e) => await PaketHesaplaAsync();

        lblPaketTablo.Location = new Point(14, 80);
        lblPaketTablo.AutoSizeMode = LabelAutoSizeMode.Vertical;
        lblPaketTablo.Width = genislik - 50;
        lblPaketTablo.Appearance.Font = new Font("Consolas", 9.5f);

        lblPaketYorum.Location = new Point(14, 200);
        lblPaketYorum.AutoSizeMode = LabelAutoSizeMode.Vertical;
        lblPaketYorum.Width = genislik - 50;
        lblPaketYorum.Appearance.Font = new Font("Segoe UI", 10f, FontStyle.Italic);

        grpPaket.Controls.AddRange(new Control[] { lkpUye, btnHesapla, lblPaketTablo, lblPaketYorum });

        panel.Controls.Add(grpIslem);
        panel.Controls.Add(grpPaket);
        grpPaket.BringToFront();
        return panel;
    }

    // Sorular olduğu gibi gönderilir; işlem örneklerinde {uye} yerine kayıtlı rastgele bir üyenin adı yazılır
    private static readonly string[] OrnekSorular =
    {
        "Şu an salonda kaç kişi var, hangi salon daha dolu?",
        "Sessiz salon ile grup çalışma salonunun doluluğunu karşılaştır.",
        "Şu an boş cam kenarı masa var mı?",
        "Salondakilerden kaçı saatlik, kaçı paketli?",
        "Bugün ve yarın için bekleyen rezervasyonları listele.",
        "Paketi 3 gün içinde bitecek üyeler kimler?",
        "Bugünkü gelir ne kadar, son 7 günle karşılaştırır mısın?",
        "Paket fiyatlarımızı listele ve kısaca karşılaştır.",
        "Paketi bitmek üzere olan üyelere gönderilecek kısa bir hatırlatma mesajı yaz.",
        "Bugünkü duruma göre görevliye 3 kısa öneri ver."
    };

    private static readonly string[] OrnekIslemler =
    {
        "{uye} için yarın 14-18 arası sessiz salonda cam kenarı bir masa ayır",
        "{uye} için şimdi grup çalışma salonunda bir masa ayır ve oturt",
        "{uye} için bu akşam 19-23 arası prizli bir masa rezerve et",
        "{uye} için cumartesi 10:00-14:00 arası grup salonunda masa ayır",
        "{uye} için şimdi sessiz salonda bir masaya oturt"
    };

    private ContextMenuStrip OrnekMesajMenusu()
    {
        var menu = new ContextMenuStrip { Font = new Font("Segoe UI", 10f) };

        void Baslik(string metin)
        {
            var baslik = new ToolStripMenuItem(metin) { Enabled = false };
            baslik.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            menu.Items.Add(baslik);
        }

        Baslik("Sorular");
        foreach (var soru in OrnekSorular)
            menu.Items.Add(soru, null, async (s, e) => await OrnekGonderAsync(soru));

        menu.Items.Add(new ToolStripSeparator());
        Baslik("İşlemler (kayıtlı bir üyenin adıyla)");
        foreach (var islem in OrnekIslemler)
            menu.Items.Add(islem.Replace("{uye}", "<üye>"), null, async (s, e) => await OrnekGonderAsync(islem));

        return menu;
    }

    private async Task OrnekGonderAsync(string sablon)
    {
        if (_mesgul) return;
        var uyeler = lkpUye.Properties.DataSource as List<Uye>;
        var uye = uyeler is { Count: > 0 } ? uyeler[Random.Shared.Next(uyeler.Count)].AdSoyad : "Ali Yılmaz";
        txtSoru.Text = sablon.Replace("{uye}", uye);
        await GonderAsync();
    }

    public void Yenile()
    {
        try { lkpUye.Properties.DataSource = new UyeService().Listele(); }
        catch (Exception ex) { Mesaj.Hata(ex.Message); }
    }

    // ---------- Sohbet ----------

    private async Task GonderAsync()
    {
        var metin = txtSoru.Text.Trim();
        if (metin.Length == 0 || _mesgul) return;

        txtSoru.Text = string.Empty;
        Yaz("Sen", metin);

        await CalistirAsync(async () =>
        {
            if (IslemAsistani.IslemMi(metin))
            {
                var istek = await _islemAsistani.AnlaAsync(metin);
                if (istek.Tur != IslemTuru.Soru)
                {
                    _plan = _islemAsistani.Planla(istek);
                    _masaSirasi = 0;
                    KartiGoster();
                    Yaz("Asistan", "İsteği anladım. Sağdaki işlem kartını kontrol edip onaylayın.");
                    return;
                }
            }

            var cevap = await _asistan.SorAsync(metin, _gecmis);
            _gecmis.Add(new SohbetMesaji("user", metin));
            _gecmis.Add(new SohbetMesaji("assistant", cevap));
            Yaz("Asistan", cevap);
        }, hata => Yaz("Asistan", hata));
    }

    private void Yaz(string kim, string metin)
    {
        metin = metin.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
        // Cevap gelene kadar sekme kapatılmış olabilir
        if (IsDisposed || memoSohbet.IsDisposed) return;

        memoSohbet.Text += $"{kim}: {metin}{Environment.NewLine}{Environment.NewLine}";

        if (!memoSohbet.IsHandleCreated) return;
        memoSohbet.SelectionStart = memoSohbet.Text.Length;
        memoSohbet.ScrollToCaret();
    }

    /// <summary>Yapay zeka çağrısı sürerken arayüzü kilitler, hataları kullanıcı dostu gösterir.</summary>
    private async Task CalistirAsync(Func<Task> islem, Action<string> hataGoster)
    {
        _mesgul = true;
        yukleniyor.Visible = true;
        btnGonder.Enabled = btnHesapla.Enabled = btnOnayla.Enabled = false;
        try
        {
            await islem();
        }
        catch (IsKuraliException ex)
        {
            hataGoster(ex.Message);
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex.Message);
        }
        finally
        {
            _mesgul = false;
            if (!IsDisposed)
            {
                yukleniyor.Visible = false;
                btnGonder.Enabled = btnHesapla.Enabled = btnOnayla.Enabled = true;
            }
        }
    }

    // ---------- İşlem kartı ----------

    private void KartiGoster()
    {
        bool planVar = _plan is not null;
        btnOnayla.Visible = btnBaskaMasa.Visible = btnVazgec.Visible = planVar;

        if (_plan is null)
        {
            lblIslem.Text = "Henüz bir işlem yok.\n\nSohbete şöyle yazabilirsiniz:\n" +
                            "• Ali Yılmaz'a yarın 14-18 arası masa ayır\n" +
                            "• Ayşe Kaya'yı şimdi grup salonuna oturt";
            return;
        }

        var masa = _plan.UygunMasalar[_masaSirasi];
        var istek = _plan.Istek;
        string ne = istek.Tur == IslemTuru.Giris
            ? "Şimdi masaya oturt"
            : $"Rezervasyon, {IslemAsistani.GunMetni(istek.Baslangic)} {istek.Baslangic:HH:mm}-{istek.Bitis:HH:mm}";

        var ozellikler = new List<string>();
        if (masa.CamKenari) ozellikler.Add("cam kenarı");
        if (masa.PrizVar) ozellikler.Add("prizli");

        lblIslem.Text = $"Üye: {_plan.Uye.AdSoyad}\n" +
                        $"İşlem: {ne}\n" +
                        $"Masa: {masa.MasaNo} · {masa.Salon?.Ad}" +
                        (ozellikler.Count > 0 ? $" · {string.Join(", ", ozellikler)}" : "") +
                        $"\n\nUygun {_plan.UygunMasalar.Count} masa var ({_masaSirasi + 1}. öneri).";
        btnBaskaMasa.Enabled = _plan.UygunMasalar.Count > 1;
    }

    private void Onayla()
    {
        if (_plan is null) return;
        var masa = _plan.UygunMasalar[_masaSirasi];
        try
        {
            var sonuc = _islemAsistani.Uygula(_plan, masa);
            Yaz("Asistan", "Tamamlandı: " + sonuc);
            _plan = null;
            KartiGoster();
        }
        catch (GecerliAbonelikYokException ex)
        {
            Mesaj.Uyari(ex.Message + "\n\nÖnce Üyeler ekranından paket satışı yapın.");
        }
        catch (IsKuraliException ex)
        {
            Mesaj.Uyari(ex.Message);
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex.Message);
        }
    }

    // ---------- Paket danışmanı ----------

    private async Task PaketHesaplaAsync()
    {
        if (_mesgul) return;
        if (lkpUye.EditValue is not int uyeId)
        {
            Mesaj.Uyari("Önce bir üye seçin.");
            return;
        }

        PaketAnalizi analiz;
        try
        {
            analiz = _danisman.Hesapla(uyeId);
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex.Message);
            return;
        }

        lblPaketTablo.Text =
            $"Son {PaketDanismani.AnalizGunu} gün: {analiz.OturumSayisi} oturum, {analiz.GelinenGun} gün, {analiz.ToplamSaat:0.#} saat\n\n" +
            string.Join("\n", analiz.Maliyetler.Select(m =>
                $"{(m == analiz.EnUygun ? ">" : " ")} {m.PaketAdi,-12}{m.Tutar,9:N0} TL  {m.Hesap}"));
        lblPaketYorum.Top = lblPaketTablo.Bottom + 14;
        lblPaketYorum.Text = "Yapay zeka yorumluyor...";

        await CalistirAsync(async () =>
        {
            lblPaketYorum.Text = await _danisman.AciklaAsync(analiz);
        }, hata => lblPaketYorum.Text = hata);
    }
}