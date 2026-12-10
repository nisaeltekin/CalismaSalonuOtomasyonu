using CalismaSalonu.Business;
using DevExpress.XtraEditors;

namespace CalismaSalonu.UI;

/// <summary>Üye seçme kutularının ortak ayarları ve "yeni üye ekle" akışı.</summary>
public static class UyeSecimYardimcisi
{
    public static List<UyeSecimSatiri> Satirlar(UyeService uyeService)
    {
        var simdi = DateTime.Now;
        return uyeService.ListeleAboneliklerle()
            .Select(u => new UyeSecimSatiri(u.Id, u.AdSoyad, u.TcKimlikNo, u.Telefon,
                                            u.GecerliAbonelik(simdi)?.Paket.Ad ?? "Yok"))
            .ToList();
    }

    /// <summary>Aranabilir üye listesini hazırlar.</summary>
    public static void Hazirla(SearchLookUpEdit kutu, UyeService uyeService)
    {
        kutu.Properties.DataSource = Satirlar(uyeService);
        kutu.Properties.DisplayMember = nameof(UyeSecimSatiri.AdSoyad);
        kutu.Properties.ValueMember = nameof(UyeSecimSatiri.Id);
        kutu.Properties.NullText = "Üye seçin veya arayın...";
        kutu.Properties.PopupFormSize = new Size(600, 320);
    }

    /// <summary>
    /// Yeni üye kayıt penceresini açar. Kaydedilirse isteğe bağlı olarak paket satışı önerir,
    /// listeyi yeniler ve yeni üyeyi seçili hale getirir.
    /// </summary>
    public static void YeniUyeEkle(IWin32Window sahip, SearchLookUpEdit kutu, UyeService uyeService)
    {
        using var uyeFormu = new UyeDuzenleForm();
        if (uyeFormu.ShowDialog(sahip) != DialogResult.OK || uyeFormu.KaydedilenUyeId is not int uyeId)
            return;

        if (Mesaj.Onay($"{uyeFormu.KaydedilenUyeAdi} kaydedildi.\n\n" +
                       "Masaya oturabilmesi için geçerli bir paketi olmalı.\n" +
                       "Şimdi paket satmak ister misiniz?"))
        {
            using var paketFormu = new PaketSatisForm(uyeId, uyeFormu.KaydedilenUyeAdi);
            paketFormu.ShowDialog(sahip);
        }

        kutu.Properties.DataSource = Satirlar(uyeService);
        kutu.EditValue = uyeId;
    }

    /// <summary>Üye kutusunun altına konacak "+ Yeni üye ekle" butonu.</summary>
    public static SimpleButton YeniUyeButonu(IWin32Window sahip, SearchLookUpEdit kutu, UyeService uyeService)
    {
        var buton = new SimpleButton { Text = "+ Yeni üye ekle" };
        buton.Click += (s, e) => Mesaj.Dene(() => YeniUyeEkle(sahip, kutu, uyeService));
        return buton;
    }
}