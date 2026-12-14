using CalismaSalonu.Business;
using CalismaSalonu.Entities;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace CalismaSalonu.UI;

public class SalonPlaniForm : XtraForm, IYenilenebilirForm
{
    public void Yenile() => Ciz();
    private readonly SalonService _salonService = new();
    private readonly MasaService _masaService = new();
    private readonly RezervasyonService _rezervasyonService = new();
    private readonly OturumService _oturumService = new();

    private readonly LookUpEdit lkpSalon = new() { Width = 240 };
    private readonly LabelControl lblOzet = new();
    private readonly SalonPlaniKontrolu plan = new() { Dock = DockStyle.Fill };
    private readonly System.Windows.Forms.Timer yenilemeTimer = new() { Interval = 30_000 };

    public SalonPlaniForm()
    {
        Text = "Salon Planı";

        lkpSalon.Properties.DisplayMember = nameof(Salon.Ad);
        lkpSalon.Properties.ValueMember = nameof(Salon.Id);
        lkpSalon.Properties.Columns.Add(new LookUpColumnInfo(nameof(Salon.Ad), "Salon"));
        lkpSalon.Properties.ShowHeader = false;
        lkpSalon.Properties.ShowFooter = false;
        lkpSalon.Margin = new Padding(0, 2, 8, 0);
        lkpSalon.EditValueChanged += (s, e) => Ciz();

        var btnYenile = ArayuzYardimci.IkonButon(Ikonlar.Yenile, "Yenile (F5)", Ciz);
        btnYenile.Size = new Size(32, 28);
        btnYenile.Margin = new Padding(0, 1, 0, 0);

        lblOzet.Appearance.Font = new Font("Segoe UI Semibold", 10f);
        lblOzet.Margin = new Padding(24, 6, 0, 0);

        var ustPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 50,
            Padding = new Padding(12, 10, 12, 0),
            BackColor = Color.Transparent,
            WrapContents = false
        };
        ustPanel.Controls.AddRange(new Control[]
        {
            Etiket("Salon:"), lkpSalon, btnYenile,
            Lejant("Boş", MasaOgesi.BosRenk),
            Lejant("Dolu", MasaOgesi.DoluRenk),
            Lejant("Rezerve (1 saat içinde)", MasaOgesi.RezerveRenk),
            GunIciLejant(),
            lblOzet
        });

        plan.MasaTiklandi += (s, masa) => MasaTiklandi(masa);

        Controls.Add(plan);      // önce Fill
        Controls.Add(ustPanel);  // sonra Top

        Load += (s, e) => SalonlariYukle();
        yenilemeTimer.Tick += (s, e) => Ciz();
        yenilemeTimer.Start();
        FormClosed += (s, e) => yenilemeTimer.Dispose();
    }

    private static LabelControl Etiket(string metin) =>
        new() { Text = metin, Margin = new Padding(0, 6, 6, 0) };

    private static LabelControl Lejant(string metin, Color renk)
    {
        var etiket = new LabelControl
        {
            Text = metin,
            AutoSizeMode = LabelAutoSizeMode.None,
            BorderStyle = BorderStyles.Simple,
            Margin = new Padding(16, 1, 0, 0)
        };
        etiket.Size = new Size(TextRenderer.MeasureText(metin, etiket.Font).Width + 24, 26);
        etiket.Appearance.BackColor = renk;
        etiket.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
        return etiket;
    }

    private static LabelControl GunIciLejant()
    {
        var etiket = new LabelControl
        {
            Text = "◥ Bugün ilerleyen saatte rezerve",
            Margin = new Padding(16, 6, 0, 0)
        };
        etiket.Appearance.ForeColor = MasaOgesi.GunIciRezervasyonRenk;
        etiket.Appearance.Font = new Font("Segoe UI Semibold", 9.5f);
        return etiket;
    }

    private void SalonlariYukle()
    {
        Mesaj.Dene(() =>
        {
            var salonlar = _salonService.Listele();
            lkpSalon.Properties.DataSource = salonlar;
            if (salonlar.Count > 0)
                lkpSalon.EditValue = salonlar[0].Id;   // ilk salon seçilir, Ciz() otomatik çalışır
        });
    }

    /// <summary>Seçili salonun planını ve masaların güncel durumunu yükler.</summary>
    private void Ciz()
    {
        if (lkpSalon.EditValue is not int salonId) return;

        Mesaj.Dene(() =>
        {
            _oturumService.SuresiDolanlariKapat();   // paketi biten masalar yeşile döner
            var simdi = DateTime.Now;
            var birSaatSonra = simdi.AddHours(1);
            var masalar = _masaService.SalonMasalari(salonId);

            // Bugünün bekleyen rezervasyonları (şu andan gün sonuna kadar)
            var bugunkuRezervasyonlar = _rezervasyonService.Listele(simdi, DateTime.Today.AddDays(1))
                .Where(r => r.Durum == RezervasyonDurumu.Bekliyor)
                .ToList();

            plan.Yukle(
                _salonService.PlanOgeleri(salonId),
                masalar.Select(m =>
                {
                    var masaninkiler = bugunkuRezervasyonlar.Where(r => r.MasaId == m.Id).ToList();
                    var yaklasan = masaninkiler.FirstOrDefault(r => r.BaslangicZamani < birSaatSonra);   // sarı
                    var gunIci = masaninkiler.Where(r => r.BaslangicZamani >= birSaatSonra);          // turuncu köşe
                    return new MasaOgesi(m, yaklasan, gunIci);
                }));

            int dolu = masalar.Count(m => m.DoluMu);
            int oran = masalar.Count == 0 ? 0 : 100 * dolu / masalar.Count;
            lblOzet.Text = $"Dolu: {dolu} / {masalar.Count}   •   Doluluk: %{oran}";
        });
    }

    /// <summary>Masaya tıklanınca önce işlem seçtirir (giriş / çıkış / rezervasyon), sonra ilgili pencereyi açar.</summary>
    private void MasaTiklandi(MasaOgesi masa)
    {
        yenilemeTimer.Stop();   // pencere açıkken plan yenilenmesin
        Mesaj.Dene(() =>
        {
            MasaIslemi islem;
            using (var secim = new MasaIslemSecimForm(masa))
            {
                if (secim.ShowDialog(this) != DialogResult.OK) return;
                islem = secim.Secim;
            }

            Form form = islem switch
            {
                MasaIslemi.Cikis => new OturumKapatForm(masa.AktifOturum!.Id),
                MasaIslemi.Rezervasyon => new RezervasyonEkleForm(masa.Masa),
                _ => new OturumAcForm(masa.Masa, masa.YaklasanRezervasyon)
            };

            using (form)
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                    Ciz();
            }
        });
        yenilemeTimer.Start();
    }
}