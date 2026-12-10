namespace CalismaSalonu.Business;

/// <summary>
/// İş kuralı ihlallerinin atası. Arayüz bu türü yakalayıp kullanıcıya uyarı olarak gösterir.
/// Aşağıdaki özel istisnalar bundan türer.
/// </summary>
public class IsKuraliException : Exception
{
    public IsKuraliException(string mesaj) : base(mesaj) { }
}

public class MasaDoluException : IsKuraliException
{
    public string MasaNo { get; }

    public MasaDoluException(string masaNo)
        : base($"{masaNo} numaralı masa şu anda dolu.")
    {
        MasaNo = masaNo;
    }
}

public class RezervasyonCakismaException : IsKuraliException
{
    public RezervasyonCakismaException(string masaNo, DateTime baslangic, DateTime bitis)
        : base($"{masaNo} masası {baslangic:dd.MM.yyyy HH:mm} - {bitis:HH:mm} aralığında başka bir rezervasyonla çakışıyor.") { }
}

public class GecerliAbonelikYokException : IsKuraliException
{
    public GecerliAbonelikYokException(string uyeAdi)
        : base($"{uyeAdi} adlı üyenin geçerli bir aboneliği yok. Önce paket satışı yapın.") { }
}

public class YetkisizIslemException : IsKuraliException
{
    public YetkisizIslemException()
        : base("Bu işlem için yönetici yetkisi gereklidir.") { }
}