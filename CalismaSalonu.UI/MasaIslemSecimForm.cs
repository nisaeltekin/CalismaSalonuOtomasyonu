using DevExpress.XtraEditors;

namespace CalismaSalonu.UI;

public enum MasaIslemi { Giris, Cikis, Rezervasyon }

/// <summary>Salon planında masaya tıklanınca yapılacak işlemi seçtiren küçük pencere.</summary>
public class MasaIslemSecimForm : XtraForm
{
    public MasaIslemi Secim { get; private set; }

    public MasaIslemSecimForm(MasaOgesi masa)
    {
        ArayuzYardimci.DialogAyarla(this, $"Masa {masa.Masa.MasaNo}", 440, 230);

        // Üstte masa bilgileri (bilgi balonundaki satırlar, son "tıklayın" satırı hariç)
        var satirlar = masa.IpucuMetni().Split('\n');
        var lblBilgi = new LabelControl
        {
            Text = string.Join("\n", satirlar.Take(satirlar.Length - 1)),
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Dock = DockStyle.Top,
            Padding = new Padding(20, 16, 20, 8)
        };
        lblBilgi.Appearance.Font = new Font("Segoe UI", 10f);

        var ilkIslem = masa.Durum == MasaDurumu.Dolu
            ? BuyukButon("Çıkış Yap", MasaIslemi.Cikis)
            : BuyukButon("Masaya Giriş", MasaIslemi.Giris);

        var butonlar = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20, 8, 20, 0),
            BackColor = Color.Transparent
        };
        butonlar.Controls.Add(ilkIslem);
        butonlar.Controls.Add(BuyukButon("Rezervasyon Yap", MasaIslemi.Rezervasyon));

        Controls.Add(butonlar);   // önce Fill
        Controls.Add(lblBilgi);   // sonra Top

        CancelButton = new SimpleButton { DialogResult = DialogResult.Cancel };   // Esc ile kapanır
    }

    private SimpleButton BuyukButon(string metin, MasaIslemi islem)
    {
        var buton = new SimpleButton
        {
            Text = metin,
            Size = new Size(190, 64),
            Margin = new Padding(0, 0, 12, 0)
        };
        buton.Appearance.Font = new Font("Segoe UI Semibold", 11f);
        buton.Click += (s, e) =>
        {
            Secim = islem;
            DialogResult = DialogResult.OK;
            Close();
        };
        return buton;
    }
}