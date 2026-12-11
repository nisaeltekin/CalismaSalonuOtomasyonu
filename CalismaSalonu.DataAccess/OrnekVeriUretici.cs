using CalismaSalonu.Entities;
using Microsoft.EntityFrameworkCore;

namespace CalismaSalonu.DataAccess;

public record OrnekVeriSonucu(int UyeSayisi, int OturumSayisi, int OdemeSayisi, int RezervasyonSayisi, decimal ToplamGelir);

/// <summary>
/// Sunum ve test için son X güne ait gerçekçi örnek veri üretir.
/// Üretilen üyeler Notlar alanındaki işaretle tanınır, böylece tek tuşla silinebilir.
/// </summary>
public static class OrnekVeriUretici
{
    public const string Isaret = "Örnek veri";

    private static readonly string[] Adlar =
    {
        "Ahmet", "Mehmet", "Ayşe", "Fatma", "Zeynep", "Elif", "Emre", "Burak", "Selin", "Merve",
        "Can", "Deniz", "Ece", "Kerem", "Yusuf", "Esra", "Berk", "İrem", "Oğuz", "Damla",
        "Furkan", "Gizem", "Hakan", "Nisa", "Ömer", "Sude", "Tuna", "Yağmur", "Batuhan", "Ceren"
    };

    private static readonly string[] Soyadlar =
    {
        "Yılmaz", "Kaya", "Demir", "Şahin", "Çelik", "Yıldız", "Yıldırım", "Öztürk", "Aydın", "Özdemir",
        "Arslan", "Doğan", "Kılıç", "Aslan", "Çetin", "Kara", "Koç", "Kurt", "Özkan", "Şimşek"
    };

    private static readonly string[] Bolumler =
    {
        "Bilgisayar Mühendisliği", "Tıp", "Hukuk", "İşletme", "Psikoloji", "Mimarlık",
        "Elektrik-Elektronik Müh.", "YKS hazırlık", "KPSS hazırlık", "Matematik"
    };

    public static bool VarMi()
    {
        using var ctx = new CalismaSalonuContext();
        return ctx.Uyeler.Any(u => u.Notlar == Isaret);
    }

    public static OrnekVeriSonucu Olustur(int uyeSayisi, int gunSayisi, int? personelId)
    {
        using var ctx = new CalismaSalonuContext();
        var rnd = new Random(2026);   // sabit tohum: her seferinde aynı dağılım
        var simdi = DateTime.Now;
        var bugun = DateTime.Today;
        var ilkGun = bugun.AddDays(-gunSayisi);

        var paketler = ctx.AbonelikPaketleri.Where(p => p.Aktif).ToList();
        var saatlik = paketler.OfType<SaatlikPaket>().FirstOrDefault()
            ?? throw new InvalidOperationException("Örnek veri için aktif bir saatlik paket gerekli.");
        var sureliler = paketler.OfType<SureliPaket>().ToList();

        var masaIdler = ctx.Masalar.Where(m => m.Aktif).Select(m => m.Id).ToList();
        if (masaIdler.Count == 0)
            throw new InvalidOperationException("Örnek veri için aktif masa gerekli.");

        var doluMasalar = ctx.Oturumlar.Where(o => o.Aktif && o.CikisZamani == null).Select(o => o.MasaId).ToHashSet();
        var tcler = ctx.Uyeler.Select(u => u.TcKimlikNo).ToHashSet();

        int RastgeleMasa() => masaIdler[rnd.Next(masaIdler.Count)];

        int? BosMasaAyir()
        {
            var bos = masaIdler.Where(id => !doluMasalar.Contains(id)).ToList();
            if (bos.Count == 0) return null;
            var id = bos[rnd.Next(bos.Count)];
            doluMasalar.Add(id);
            return id;
        }

        OdemeYontemi Yontem() => (OdemeYontemi)rnd.Next(1, 4);

        string YeniTc()
        {
            string tc;
            do tc = rnd.Next(1, 10) + rnd.NextInt64(0, 10_000_000_000).ToString("D10");
            while (!tcler.Add(tc));
            return tc;
        }

        // Saatlik üye: bazı günler gelir, çıkışta oturum ücretini öder
        void SaatlikKullanim(Uye uye, DateTime kayit)
        {
            var abonelik = new UyeAbonelik
            {
                PaketId = saatlik.Id,
                BaslangicTarihi = kayit,
                BitisTarihi = null,
                OdenenTutar = 0,
                OlusturmaTarihi = kayit
            };
            uye.Abonelikler.Add(abonelik);
            double gelmeOlasiligi = 0.15 + rnd.NextDouble() * 0.45;

            for (var gun = kayit.Date; gun <= bugun; gun = gun.AddDays(1))
            {
                if (rnd.NextDouble() > gelmeOlasiligi) continue;

                var giris = gun.AddHours(rnd.Next(8, 20)).AddMinutes(rnd.Next(0, 60));
                if (giris < kayit || giris > simdi) continue;

                var cikis = giris.AddMinutes(rnd.Next(60, 360));
                if (cikis.Date != gun) cikis = gun.AddHours(23).AddMinutes(30);

                if (cikis > simdi)
                {
                    // Şu an hâlâ salonda olanlar
                    if (BosMasaAyir() is int bosMasa)
                        uye.Oturumlar.Add(new Oturum
                        {
                            MasaId = bosMasa,
                            UyeAbonelik = abonelik,
                            GirisZamani = giris,
                            OlusturmaTarihi = giris
                        });
                    continue;
                }

                var ucret = saatlik.OturumUcretiHesapla(cikis - giris);   // polimorfik hesap
                var oturum = new Oturum
                {
                    MasaId = RastgeleMasa(),
                    UyeAbonelik = abonelik,
                    GirisZamani = giris,
                    CikisZamani = cikis,
                    Ucret = ucret,
                    OlusturmaTarihi = giris
                };
                uye.Oturumlar.Add(oturum);

                if (ucret > 0)
                    uye.Odemeler.Add(new Odeme
                    {
                        Tutar = ucret,
                        OdemeTarihi = cikis,
                        Yontem = Yontem(),
                        PersonelId = personelId,
                        Oturum = oturum,
                        Aciklama = "Saatlik kullanım",
                        OlusturmaTarihi = cikis
                    });
            }
        }

        // Süreli üye: paket alır, masa paket bitene kadar ona ayrılır; bir kısmı yeniler
        void SureliKullanim(Uye uye, SureliPaket paket, DateTime kayit)
        {
            var baslangic = kayit;
            while (baslangic <= simdi)
            {
                var bitis = paket.BitisTarihiHesapla(baslangic) ?? baslangic.Date.AddDays(paket.GunSayisi).AddTicks(-1);
                var abonelik = new UyeAbonelik
                {
                    PaketId = paket.Id,
                    BaslangicTarihi = baslangic,
                    BitisTarihi = bitis,
                    OdenenTutar = paket.Fiyat,
                    OlusturmaTarihi = baslangic
                };
                uye.Abonelikler.Add(abonelik);

                if (paket.Fiyat > 0)
                    uye.Odemeler.Add(new Odeme
                    {
                        Tutar = paket.Fiyat,
                        OdemeTarihi = baslangic,
                        Yontem = Yontem(),
                        PersonelId = personelId,
                        UyeAbonelik = abonelik,
                        Aciklama = $"{paket.Ad} paket satışı",
                        OlusturmaTarihi = baslangic
                    });

                var giris = baslangic.AddMinutes(rnd.Next(5, 90));
                if (giris <= simdi)
                {
                    bool devamEdiyor = bitis > simdi;
                    int? masaId = devamEdiyor ? BosMasaAyir() : RastgeleMasa();
                    if (masaId is int id)
                        uye.Oturumlar.Add(new Oturum
                        {
                            MasaId = id,
                            UyeAbonelik = abonelik,
                            GirisZamani = giris,
                            PlanlananBitis = bitis,
                            CikisZamani = devamEdiyor ? null : bitis,
                            Ucret = 0,
                            OlusturmaTarihi = giris
                        });
                }

                // Paket bitince bazı üyeler hemen yeniler, bazıları birkaç gün ara verir
                baslangic = bitis.AddTicks(1).Date.AddDays(rnd.Next(0, 4)).AddHours(rnd.Next(9, 14));
            }
        }

        // ---- Üyeler ----
        var uyeler = new List<Uye>();
        for (int i = 0; i < uyeSayisi; i++)
        {
            var kayit = ilkGun.AddDays(rnd.Next(0, 4)).AddHours(rnd.Next(9, 18));
            var uye = new Uye
            {
                Ad = Adlar[rnd.Next(Adlar.Length)],
                Soyad = Soyadlar[rnd.Next(Soyadlar.Length)],
                Telefon = "05" + rnd.Next(30, 56) + rnd.Next(1_000_000, 10_000_000),
                TcKimlikNo = YeniTc(),
                OkulBolum = Bolumler[rnd.Next(Bolumler.Length)],
                Notlar = Isaret,
                OlusturmaTarihi = kayit
            };

            if (sureliler.Count > 0 && rnd.NextDouble() < 0.45)
                SureliKullanim(uye, sureliler[rnd.Next(sureliler.Count)], kayit);
            else
                SaatlikKullanim(uye, kayit);

            uyeler.Add(uye);
        }

        // ---- Rezervasyonlar ----
        var saatlikUyeler = uyeler.Where(u => u.Abonelikler.All(a => a.BitisTarihi is null)).ToList();
        (int bas, int bit)[] dilimler = { (10, 14), (14, 18), (18, 22) };
        int rezervasyonSayisi = 0;

        // Bugün ve yarın için bekleyenler (planda turuncu / sarı görünür)
        for (int i = 0; i < 12 && saatlikUyeler.Count > 0; i++)
        {
            var (bas, bit) = dilimler[rnd.Next(dilimler.Length)];
            var gun = bugun.AddDays(rnd.Next(0, 2));
            if (gun.AddHours(bas) <= simdi) gun = gun.AddDays(1);
            if (BosMasaAyir() is not int masaId) break;

            saatlikUyeler[rnd.Next(saatlikUyeler.Count)].Rezervasyonlar.Add(new Rezervasyon
            {
                MasaId = masaId,
                BaslangicZamani = gun.AddHours(bas),
                BitisZamani = gun.AddHours(bit),
                Durum = RezervasyonDurumu.Bekliyor,
                Not = Isaret,
                OlusturmaTarihi = simdi
            });
            rezervasyonSayisi++;
        }

        // Geçmiş rezervasyonlar (gelen / gelmeyen)
        for (int i = 0; i < 15 && saatlikUyeler.Count > 0; i++)
        {
            var (bas, bit) = dilimler[rnd.Next(dilimler.Length)];
            var gun = bugun.AddDays(-rnd.Next(1, gunSayisi));
            saatlikUyeler[rnd.Next(saatlikUyeler.Count)].Rezervasyonlar.Add(new Rezervasyon
            {
                MasaId = RastgeleMasa(),
                BaslangicZamani = gun.AddHours(bas),
                BitisZamani = gun.AddHours(bit),
                Durum = rnd.NextDouble() < 0.75 ? RezervasyonDurumu.Tamamlandi : RezervasyonDurumu.Gelmedi,
                Not = Isaret,
                OlusturmaTarihi = gun.AddDays(-1)
            });
            rezervasyonSayisi++;
        }

        ctx.Uyeler.AddRange(uyeler);
        ctx.SaveChanges();

        var odemeler = uyeler.SelectMany(u => u.Odemeler).ToList();
        return new OrnekVeriSonucu(uyeler.Count, uyeler.Sum(u => u.Oturumlar.Count),
                                   odemeler.Count, rezervasyonSayisi, odemeler.Sum(o => o.Tutar));
    }

    /// <summary>Örnek üyeleri ve onlara bağlı tüm kayıtları siler. Silinen üye sayısını döndürür.</summary>
    public static int Sil()
    {
        using var ctx = new CalismaSalonuContext();
        using var islem = ctx.Database.BeginTransaction();

        // İlişkiler Restrict olduğu için önce bağlı kayıtlar silinir
        ctx.Odemeler.Where(o => o.Uye.Notlar == Isaret).ExecuteDelete();
        ctx.Oturumlar.Where(o => o.Uye.Notlar == Isaret).ExecuteDelete();
        ctx.Rezervasyonlar.Where(r => r.Uye.Notlar == Isaret).ExecuteDelete();
        ctx.UyeAbonelikleri.Where(a => a.Uye.Notlar == Isaret).ExecuteDelete();
        int silinen = ctx.Uyeler.Where(u => u.Notlar == Isaret).ExecuteDelete();

        islem.Commit();
        return silinen;
    }
}