using CalismaSalonu.Entities;
using static CalismaSalonu.Entities.PlanOgesiTuru;

namespace CalismaSalonu.DataAccess;

/// <summary>
/// İki salonun kat planı: masaların konumları, sandalye yönleri, duvarlar, pencereler, kapılar ve odalar.
/// Masa numaraları sırayla verilir: Sessiz Salon 1-150, Grup Çalışma Salonu 151-250.
/// </summary>
internal static class SalonPlanVerisi
{
    private static readonly DateTime Tarih = new(2026, 12, 1);

    private static readonly int[] UzunMasaY = { 60, 156, 252, 348, 444 };
    private static readonly (int X, int Y)[] YuvarlakMerkezleri =
        { (340, 120), (340, 280), (340, 440), (450, 120), (450, 280), (450, 440) };

    public static List<Salon> Salonlar() => new()
    {
        new Salon
        {
            Id = 1, Ad = "Sessiz Salon", Tur = SalonTuru.Sessiz,
            Aciklama = "150 kişilik bireysel çalışma salonu",
            PlanGenislik = 640, PlanYukseklik = 410, OlusturmaTarihi = Tarih
        },
        new Salon
        {
            Id = 2, Ad = "Grup Çalışma Salonu", Tur = SalonTuru.GrupCalisma,
            Aciklama = "Odalar, uzun ve yuvarlak masalardan oluşan 100 kişilik salon",
            PlanGenislik = 700, PlanYukseklik = 570, OlusturmaTarihi = Tarih
        }
    };

    private static int OdaKapasitesi(int odaSirasi) => odaSirasi is 0 or 7 ? 3 : 4;

    public static List<Masa> Masalar()
    {
        var liste = new List<Masa>();

        // Masa numarası eklenme sırasına göre otomatik verilir (1, 2, 3 ...)
        void Ekle(int salonId, string grup, int x, int y, int yon, int boyut, bool cam = false)
        {
            int id = liste.Count + 1;
            liste.Add(new Masa
            {
                Id = id,
                SalonId = salonId,
                MasaNo = id.ToString(),
                Grup = grup,
                X = x,
                Y = y,
                SandalyeYonu = yon,
                Boyut = boyut,
                PrizVar = true,
                CamKenari = cam,
                OlusturmaTarihi = Tarih
            });
        }

        void Sira(string grup, int adet, int x0, int y0, int dx, int dy, int yon, bool cam = false)
        {
            for (int i = 0; i < adet; i++)
                Ekle(1, grup, x0 + i * dx, y0 + i * dy, yon, 14, cam);
        }

        // ===== Sessiz Salon: 1-150 =====
        Sira("Üst pencere sırası", 30, 91, 57, 16, 0, 180, cam: true);  // 1-30
        Sira("Sağ duvar sırası", 20, 595, 57, 0, 16, 270);             // 31-50
        Sira("Alt pencere sırası", 30, 91, 361, 16, 0, 0, cam: true);   // 51-80
        Sira("Çıkış sırası", 21, 107, 153, 16, 0, 0);                   // 81-101
        Sira("Giriş sırası", 21, 107, 265, 16, 0, 180);                 // 102-122
        Sira("Orta dikey sıra", 8, 451, 153, 0, 16, 90);                // 123-130
        Sira("Orta ada (sol)", 10, 515, 137, 0, 16, 270);               // 131-140
        Sira("Orta ada (sağ)", 10, 531, 137, 0, 16, 90);                // 141-150

        // ===== Grup Çalışma Salonu: 151-250 =====
        // 5 uzun masa: önce üstteki 4, sonra alttaki 4 masa
        for (int n = 0; n < UzunMasaY.Length; n++)
        {
            int x0 = 120, y0 = UzunMasaY[n];
            string grup = $"Uzun masa {n + 1}";
            for (int i = 0; i < 4; i++)
                Ekle(2, grup, x0 + 9 + i * 20, y0 + 9, 0, 18);
            for (int i = 0; i < 4; i++)
                Ekle(2, grup, x0 + 9 + i * 20, y0 + 29, 180, 18);
        }

        // 6 yuvarlak masa: her biri çember üzerinde 5 tek kişilik masa
        for (int n = 0; n < YuvarlakMerkezleri.Length; n++)
        {
            var (cx, cy) = YuvarlakMerkezleri[n];
            for (int s = 0; s < 5; s++)
            {
                int yon = s * 72;                                   // 0 = üst, saat yönünde
                double radyan = (yon - 90) * Math.PI / 180;
                Ekle(2, $"Yuvarlak {n + 1}",
                     cx + (int)Math.Round(20 * Math.Cos(radyan)),
                     cy + (int)Math.Round(20 * Math.Sin(radyan)),
                     yon, 16);
            }
        }

        // 8 oda: Oda 1 ve Oda 8 3 kişilik, diğerleri 4 kişilik
        for (int i = 0; i < 8; i++)
        {
            int ty = 44 + i * 62 + 13;
            string grup = $"Oda {i + 1}";
            Ekle(2, grup, 616, ty + 8, 0, 16);
            Ekle(2, grup, 634, ty + 8, 0, 16);
            if (OdaKapasitesi(i) == 4)
            {
                Ekle(2, grup, 616, ty + 26, 180, 16);
                Ekle(2, grup, 634, ty + 26, 180, 16);
            }
            else
            {
                Ekle(2, grup, 625, ty + 26, 180, 16);
            }
        }

        return liste;
    }

    public static List<PlanOgesi> PlanOgeleri()
    {
        var liste = new List<PlanOgesi>();

        void Ekle(int salonId, PlanOgesiTuru tur, int x, int y, int genislik, int yukseklik, string? metin = null) =>
            liste.Add(new PlanOgesi
            {
                Id = liste.Count + 1,
                SalonId = salonId,
                Tur = tur,
                X = x,
                Y = y,
                Genislik = genislik,
                Yukseklik = yukseklik,
                Metin = metin,
                OlusturmaTarihi = Tarih
            });

        void Yazi(int salonId, int x, int y, string metin) => Ekle(salonId, Etiket, x, y, 0, 0, metin);

        // ===== Sessiz Salon: pencere ve duvarlar masalara bitişik =====
        Ekle(1, Zemin, 84, 50, 518, 318);
        Ekle(1, Pencere, 84, 46, 518, 4);
        Ekle(1, Pencere, 84, 368, 518, 4);
        Ekle(1, Duvar, 602, 46, 4, 326);
        Ekle(1, Duvar, 80, 46, 4, 87);
        Ekle(1, Duvar, 80, 173, 4, 72);     // iki kapı arası duvar
        Ekle(1, Duvar, 80, 285, 4, 87);
        Ekle(1, Kapi, 78, 133, 8, 40, "Çıkış");
        Ekle(1, Kapi, 78, 245, 8, 40, "Giriş");
        Yazi(1, 343, 38, "Pencere");
        Yazi(1, 343, 381, "Pencere");
        Yazi(1, 267, 209, "Koridor");

        Ekle(2, Zemin, 80, 36, 580, 508);
        Ekle(2, Pencere, 80, 36, 432, 4);
        Ekle(2, Pencere, 80, 540, 432, 4);
        Ekle(2, Duvar, 76, 36, 4, 232);
        Ekle(2, Duvar, 76, 312, 4, 232);
        Ekle(2, Duvar, 660, 36, 4, 508);
        Ekle(2, Kapi, 76, 268, 8, 44, "Giriş");
        Yazi(2, 296, 24, "Pencere");
        Yazi(2, 296, 556, "Pencere");

        for (int i = 0; i < 8; i++)
        {
            int y = 44 + i * 62;
            Ekle(2, Oda, 520, y, 136, 60, $"Oda {i + 1}\n{OdaKapasitesi(i)} kişilik");
            Ekle(2, Kapi, 518, y + 22, 4, 16);   // oda kapısı
        }

        for (int n = 0; n < UzunMasaY.Length; n++)
            Yazi(2, 248, UzunMasaY[n] + 20, $"Uzun masa {n + 1}");

        for (int n = 0; n < YuvarlakMerkezleri.Length; n++)
            Yazi(2, YuvarlakMerkezleri[n].X, YuvarlakMerkezleri[n].Y + 54, $"Yuvarlak {n + 1}");

        return liste;
    }
}