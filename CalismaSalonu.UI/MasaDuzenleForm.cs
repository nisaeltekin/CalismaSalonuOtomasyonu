using CalismaSalonu.Business;
using CalismaSalonu.Entities;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;

namespace CalismaSalonu.UI;

public class MasaDuzenleForm : XtraForm
{
    private readonly MasaService _masaService = new();
    private readonly Masa _masa;

    private readonly TextEdit txtKonum = new();
    private readonly CheckEdit chkPriz = new() { Text = "Priz var" };
    private readonly CheckEdit chkCam = new() { Text = "Cam kenarı" };
    private readonly SimpleButton btnKaydet = ArayuzYardimci.AnaButon("Kaydet");
    private readonly SimpleButton btnIptal = new() { Text = "İptal" };

    public MasaDuzenleForm(int masaId)
    {
        _masa = _masaService.Getir(masaId);
        ArayuzYardimci.DialogAyarla(this, $"Masa {_masa.MasaNo} - Düzenle", 420, 230);

        txtKonum.Text = _masa.Grup;
        chkPriz.Checked = _masa.PrizVar;
        chkCam.Checked = _masa.CamKenari;

        var layout = new LayoutControl { Dock = DockStyle.Fill };
        layout.AddItem("Konum", txtKonum);
        layout.AddItem(" ", chkPriz);
        layout.AddItem(" ", chkCam);

        Controls.Add(layout);
        Controls.Add(ArayuzYardimci.AltButonPaneli(btnIptal, btnKaydet));

        btnKaydet.Click += (s, e) => Kaydet();
        btnIptal.DialogResult = DialogResult.Cancel;
        CancelButton = btnIptal;
        AcceptButton = btnKaydet;   // Enter ile kaydet
    }

    private void Kaydet()
    {
        bool basarili = Mesaj.Dene(() =>
        {
            _masa.Grup = txtKonum.Text;
            _masa.PrizVar = chkPriz.Checked;
            _masa.CamKenari = chkCam.Checked;
            _masaService.Guncelle(_masa);
        });

        if (basarili)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}