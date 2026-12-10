using CalismaSalonu.Business;
using CalismaSalonu.Entities;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;

namespace CalismaSalonu.UI;

public class RezervasyonEkleForm : XtraForm
{
    private readonly UyeService _uyeService = new();
    private readonly SalonService _salonService = new();
    private readonly MasaService _masaService = new();
    private readonly RezervasyonService _rezervasyonService = new();

    private readonly SearchLookUpEdit slkUye = new();
    private readonly LookUpEdit lkpSalon = new();
    private readonly LookUpEdit lkpMasa = new();
    private readonly DateEdit dtTarih = new();
    private readonly ComboBoxEdit cmbBaslangic = new();
    private readonly ComboBoxEdit cmbBitis = new();
    private readonly TextEdit txtNot = new();
    private readonly SimpleButton btnKaydet = ArayuzYardimci.AnaButon("Rezervasyon Yap");
    private readonly SimpleButton btnIptal = new() { Text = "İptal" };

    /// <param name="sabitMasa">Salon planından gelindiyse seçili masa; salon ve masa kilitlenir.</param>
    public RezervasyonEkleForm(Masa? sabitMasa = null)
    {
        ArayuzYardimci.DialogAyarla(this, "Yeni Rezervasyon", 520, 420);

        UyeSecimYardimcisi.Hazirla(slkUye, _uyeService);

        // Salon → seçilince o salonun masaları yüklenir
        lkpSalon.Properties.DataSource = _salonService.Listele();
        lkpSalon.Properties.DisplayMember = nameof(Salon.Ad);
        lkpSalon.Properties.ValueMember = nameof(Salon.Id);
        lkpSalon.Properties.Columns.Add(new LookUpColumnInfo(nameof(Salon.Ad), "Salon"));
        lkpSalon.Properties.ShowHeader = false;
        lkpSalon.Properties.NullText = "Salon seçin...";
        lkpSalon.EditValueChanged += (s, e) => MasalariYukle();

        lkpMasa.Properties.DisplayMember = nameof(Masa.MasaNo);
        lkpMasa.Properties.ValueMember = nameof(Masa.Id);
        lkpMasa.Properties.Columns.Add(new LookUpColumnInfo(nameof(Masa.MasaNo), "Masa"));
        lkpMasa.Properties.Columns.Add(new LookUpColumnInfo(nameof(Masa.Grup), "Konum"));
        lkpMasa.Properties.NullText = "Masa seçin...";

        // Saatler: 07:00 - 23:30 arası yarım saatlik dilimler
        var saatler = Enumerable.Range(14, 34)
            .Select(i => TimeSpan.FromMinutes(i * 30).ToString(@"hh\:mm"))
            .ToArray();
        foreach (var cmb in new[] { cmbBaslangic, cmbBitis })
        {
            cmb.Properties.Items.AddRange(saatler);
            cmb.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        }

        VarsayilanZamaniAyarla();
        dtTarih.Properties.MinValue = DateTime.Today;
        cmbBaslangic.SelectedIndexChanged += (s, e) => BitisiAyarla();

        var layout = new LayoutControl { Dock = DockStyle.Fill };
        layout.AddItem("Üye", slkUye);
        layout.AddItem(" ", UyeSecimYardimcisi.YeniUyeButonu(this, slkUye, _uyeService));
        layout.AddItem("Salon", lkpSalon);
        layout.AddItem("Masa", lkpMasa);
        layout.AddItem("Tarih", dtTarih);
        layout.AddItem("Başlangıç", cmbBaslangic);
        layout.AddItem("Bitiş", cmbBitis);
        layout.AddItem("Not", txtNot);

        Controls.Add(layout);
        Controls.Add(ArayuzYardimci.AltButonPaneli(btnIptal, btnKaydet));

        btnKaydet.Click += (s, e) => Kaydet();
        btnIptal.DialogResult = DialogResult.Cancel;
        CancelButton = btnIptal;

        if (sabitMasa is not null)
        {
            lkpSalon.EditValue = sabitMasa.SalonId;   // masalar otomatik yüklenir
            lkpMasa.EditValue = sabitMasa.Id;
            lkpSalon.Enabled = false;
            lkpMasa.Enabled = false;
            Text = $"Yeni Rezervasyon - Masa {sabitMasa.MasaNo}";
        }
    }
    /// <summary>
    /// Bir sonraki yarım saatten başlayan 2 saatlik rezervasyon önerir.
    /// Bugün için uygun saat kalmadıysa (23:00'ten sonra) yarın 08:00'i önerir.
    /// </summary>
    private void VarsayilanZamaniAyarla()
    {
        var simdi = DateTime.Now;
        var sonraki = new DateTime(simdi.Year, simdi.Month, simdi.Day, simdi.Hour, 0, 0)
            .AddMinutes(simdi.Minute < 30 ? 30 : 60);

        bool bugunYerVar = sonraki.Date == DateTime.Today && sonraki.TimeOfDay <= new TimeSpan(23, 0, 0);

        if (bugunYerVar)
        {
            dtTarih.EditValue = DateTime.Today;
            cmbBaslangic.EditValue = sonraki.Hour < 7 ? "08:00" : sonraki.ToString("HH:mm");
        }
        else
        {
            dtTarih.EditValue = DateTime.Today.AddDays(1);
            cmbBaslangic.EditValue = "08:00";
        }
        BitisiAyarla();
    }

    private void BitisiAyarla()
    {
        int i = cmbBaslangic.SelectedIndex;
        if (i < 0) return;
        int bitisIndeksi = Math.Min(i + 4, cmbBitis.Properties.Items.Count - 1);   // +2 saat
        cmbBitis.SelectedIndex = bitisIndeksi;
    }

    private void MasalariYukle()
    {
        lkpMasa.EditValue = null;
        if (lkpSalon.EditValue is not int salonId)
        {
            lkpMasa.Properties.DataSource = null;
            return;
        }
        Mesaj.Dene(() => lkpMasa.Properties.DataSource = _masaService.SalonMasalari(salonId));
    }

    private void Kaydet()
    {
        bool basarili = Mesaj.Dene(() =>
        {
            if (slkUye.EditValue is not int uyeId)
                throw new IsKuraliException("Lütfen bir üye seçin.");
            if (lkpMasa.EditValue is not int masaId)
                throw new IsKuraliException("Lütfen bir salon ve masa seçin.");
            if (dtTarih.EditValue is not DateTime tarih)
                throw new IsKuraliException("Lütfen bir tarih seçin.");
            if (cmbBaslangic.EditValue is not string bas || cmbBitis.EditValue is not string bit)
                throw new IsKuraliException("Lütfen başlangıç ve bitiş saatlerini seçin.");

            var baslangic = tarih.Date + TimeSpan.Parse(bas);
            var bitis = tarih.Date + TimeSpan.Parse(bit);
            var not = string.IsNullOrWhiteSpace(txtNot.Text) ? null : txtNot.Text.Trim();

            var r = _rezervasyonService.Olustur(uyeId, masaId, baslangic, bitis, not);
            Mesaj.Bilgi($"Rezervasyon oluşturuldu.\n{r.BaslangicZamani:dd.MM.yyyy HH:mm} - {r.BitisZamani:HH:mm}");
        });

        if (basarili)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}