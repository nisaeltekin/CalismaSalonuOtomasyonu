namespace CalismaSalonu.Entities;

/// <summary>
/// Kullandıkça öde: Fiyat = saatlik ücret.
/// Başlanan her saat ücretlendirilir, en az 1 saat.
/// </summary>
public class SaatlikPaket : AbonelikPaketi
{
    public override string TurAdi => "Saatlik";

    public override DateTime? BitisTarihiHesapla(DateTime baslangic) => null; // süresiz

    public override decimal OturumUcretiHesapla(TimeSpan sure)
    {
        var saat = Math.Max(1, (int)Math.Ceiling(sure.TotalHours));
        return saat * Fiyat;
    }
}