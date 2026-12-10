using CalismaSalonu.Entities;

namespace CalismaSalonu.Business;

/// <summary>Programa giriş yapmış personeli tutar. Yetki kontrolleri buradan yapılır.</summary>
public static class AktifKullanici
{
    public static Personel? Personel { get; private set; }

    public static bool GirisYapildi => Personel is not null;
    public static bool YoneticiMi => Personel?.YoneticiMi == true;

    internal static void Ayarla(Personel personel) => Personel = personel;

    public static void CikisYap() => Personel = null;

    public static void YoneticiKontrol()
    {
        if (!YoneticiMi)
            throw new YetkisizIslemException();
    }
}