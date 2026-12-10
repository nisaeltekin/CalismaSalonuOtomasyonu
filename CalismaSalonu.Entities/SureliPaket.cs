namespace CalismaSalonu.Entities;

/// <summary>
/// Günlük / haftalık / aylık gibi süreli paketler.
/// Fiyat peşin ödenir, süre boyunca oturumlar ücretsizdir.
/// </summary>
public class SureliPaket : AbonelikPaketi
{
    private int _gunSayisi = 1;

    public int GunSayisi
    {
        get => _gunSayisi;
        set => _gunSayisi = value <= 0 ? throw new ArgumentException("Gün sayısı en az 1 olmalıdır.") : value;
    }

    public override string TurAdi => GunSayisi switch
    {
        1 => "Günlük",
        7 => "Haftalık",
        30 => "Aylık",
        _ => $"{GunSayisi} Günlük"
    };

    // Son günün sonuna kadar geçerli (ör. 1 günlük paket: bugün 23:59:59'a kadar)
    public override DateTime? BitisTarihiHesapla(DateTime baslangic) =>
        baslangic.Date.AddDays(GunSayisi).AddTicks(-1);

    public override decimal OturumUcretiHesapla(TimeSpan sure) => 0m; // paket kapsamında
}