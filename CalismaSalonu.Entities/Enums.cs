namespace CalismaSalonu.Entities;

public enum PersonelRol
{
    Gorevli = 1,
    Yonetici = 2
}

public enum SalonTuru
{
    Sessiz = 1,
    GrupCalisma = 2,
    Bireysel = 3
}

public enum RezervasyonDurumu
{
    Bekliyor = 1,
    Tamamlandi = 2,
    IptalEdildi = 3,
    Gelmedi = 4
}

public enum OdemeYontemi
{
    Nakit = 1,
    KrediKarti = 2,
    Havale = 3
}