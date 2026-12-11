using CalismaSalonu.DataAccess;

namespace CalismaSalonu.Business;

/// <summary>Örnek veri oluşturma ve silme. Sadece yönetici yapabilir.</summary>
public class OrnekVeriService
{
    public const int UyeSayisi = 40;
    public const int GunSayisi = 30;

    public OrnekVeriSonucu Olustur()
    {
        AktifKullanici.YoneticiKontrol();
        if (OrnekVeriUretici.VarMi())
            throw new IsKuraliException("Örnek veri zaten oluşturulmuş. Yeniden oluşturmak için önce \"Örnek Veriyi Sil\" butonunu kullanın.");

        return OrnekVeriUretici.Olustur(UyeSayisi, GunSayisi, AktifKullanici.Personel?.Id);
    }

    public int Sil()
    {
        AktifKullanici.YoneticiKontrol();
        if (!OrnekVeriUretici.VarMi())
            throw new IsKuraliException("Silinecek örnek veri yok.");

        return OrnekVeriUretici.Sil();
    }
}