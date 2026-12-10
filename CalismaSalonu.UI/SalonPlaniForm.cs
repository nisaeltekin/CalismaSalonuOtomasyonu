using CalismaSalonu.Business;
using CalismaSalonu.Entities;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace CalismaSalonu.UI;

public class SalonPlaniForm : XtraForm
{
    private readonly SalonService _salonService = new();
    private readonly MasaService _masaService = new();
    private readonly RezervasyonService _rezervasyonService = new();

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

        var btnYenile = new SimpleButton { Text = "Yenile", Size = new Size(100, 28) };
        btnYenile.Click += (s, e) => Ciz();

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
            var simdi = DateTime.Now;
            var masalar = _masaService.SalonMasalari(salonId);
            var yaklasanlar = _rezervasyonService.Listele(simdi, simdi.AddHours(1))
                .Where(r => r.Durum == RezervasyonDurumu.Bekliyor)
                .ToList();

            plan.Yukle(
                _salonService.PlanOgeleri(salonId),
                masalar.Select(m => new MasaOgesi(m, yaklasanlar.FirstOrDefault(r => r.MasaId == m.Id))));

            int dolu = masalar.Count(m => m.DoluMu);
            int oran = masalar.Count == 0 ? 0 : 100 * dolu / masalar.Count;
            lblOzet.Text = $"Dolu: {dolu} / {masalar.Count}   •   Doluluk: %{oran}";
        });
    }

    private void MasaTiklandi(MasaOgesi masa)
    {
        yenilemeTimer.Stop();   // pencere açıkken plan yenilenmesin
        Mesaj.Dene(() =>
        {
            DialogResult sonuc;
            if (masa.AktifOturum is { } oturum)
            {
                using var form = new OturumKapatForm(oturum.Id);
                sonuc = form.ShowDialog(this);
            }
            else
            {
                using var form = new OturumAcForm(masa.Masa, masa.YaklasanRezervasyon);
                sonuc = form.ShowDialog(this);
            }

            if (sonuc == DialogResult.OK)
                Ciz();
        });
        yenilemeTimer.Start();
    }
}