using System.Globalization;
using System.Text.Json;
using CalismaSalonu.Entities;

namespace CalismaSalonu.Business;

public enum IslemTuru { Soru, Giris, Rezervasyon }

/// <summary>Yapay zekanın görevlinin cümlesinden çıkardığı istek.</summary>
public record IslemIstegi(IslemTuru Tur, string? UyeAdi, DateTime Baslangic, DateTime Bitis,
                          string? Salon, bool CamKenari, bool Priz);

/// <summary>Programın isteğe göre hazırladığı plan: kim, hangi masalar uygun.</summary>
public record IslemPlani(IslemIstegi Istek, Uye Uye, List<Masa> UygunMasalar);

/// <summary>
/// Doğal dildeki işlem isteklerini anlar ve uygular.
/// Yapay zeka sadece cümleyi yapılandırılmış veriye çevirir; masa seçimi ve kayıt
/// işlemleri iş katmanındaki servislerle, tüm kurallar uygulanarak yapılır.
/// </summary>
public class IslemAsistani
{
    private static readonly CultureInfo Tr = new("tr-TR");
    private static readonly string[] IslemKelimeleri =
        { "ayır", "rezerv", "oturt", "yerleştir", "masa ver", "masaya al" };

    private readonly IYapayZekaServisi _ai;

    public IslemAsistani(IYapayZekaServisi ai) => _ai = ai;

    /// <summary>Cümle bir işlem isteğine benziyor mu? (Hızlı ön kontrol.)</summary>
    public static bool IslemMi(string metin)
    {
        var kucuk = metin.ToLower(Tr);
        return IslemKelimeleri.Any(kucuk.Contains);
    }

    public async Task<IslemIstegi> AnlaAsync(string metin, CancellationToken iptal = default)
    {
        var simdi = DateTime.Now;
        string yarin = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");

        string talimat = $$"""
            Görevlinin yazdığı isteği JSON'a çevir. Sadece JSON döndür, açıklama yazma.
            Şu an: {{simdi.ToString("yyyy-MM-dd dddd HH:mm", Tr)}}
            Alanlar:
            "islem": "giris" (üye şimdi masaya oturacak), "rezervasyon" (ileri bir saat için masa ayırma) ya da "soru" (işlem değil)
            "uye": üyenin adı soyadı, ekleri atılmış hâliyle ("Ali Yılmaz'a" -> "Ali Yılmaz"); yoksa null
            "tarih": "yyyy-MM-dd"; "yarın", "cumartesi" gibi ifadeleri şu anki tarihe göre hesapla; yazılmamışsa bugün
            "baslangic": "HH:mm" ya da null; "bitis": "HH:mm" ya da null; 24 saat biçimi kullan ("akşam 7" = 19:00)
            "salon": "sessiz", "grup" ya da null
            "camKenari": true/false; "priz": true/false
            Örnek: "Ayşe Kaya'ya yarın 14-18 arası sessiz salonda cam kenarı masa ayır" ->
            {"islem":"rezervasyon","uye":"Ayşe Kaya","tarih":"{{yarin}}","baslangic":"14:00","bitis":"18:00","salon":"sessiz","camKenari":true,"priz":false}
            """;

        var cevap = await _ai.GonderAsync(new[]
        {
            new SohbetMesaji("system", talimat),
            new SohbetMesaji("user", metin)
        }, jsonCikti: true, iptal: iptal);

        try
        {
            using var belge = JsonDocument.Parse(JsonAyikla(cevap));
            return Donustur(belge.RootElement, simdi);
        }
        catch (JsonException)
        {
            throw new IsKuraliException("İsteği anlayamadım. Daha açık yazar mısınız? Örnek: Ali Yılmaz'a yarın 14-18 arası masa ayır");
        }
    }

    private static IslemIstegi Donustur(JsonElement k, DateTime simdi)
    {
        string? Metin(string ad) =>
            k.TryGetProperty(ad, out var d) && d.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(d.GetString())
                ? d.GetString()!.Trim() : null;
        bool Evet(string ad) => k.TryGetProperty(ad, out var d) && d.ValueKind == JsonValueKind.True;

        var tur = Metin("islem") switch
        {
            "giris" => IslemTuru.Giris,
            "rezervasyon" => IslemTuru.Rezervasyon,
            _ => IslemTuru.Soru
        };

        if (tur == IslemTuru.Soru)
            return new IslemIstegi(tur, null, simdi, simdi, null, false, false);

        DateTime baslangic, bitis;
        if (tur == IslemTuru.Giris)
        {
            baslangic = simdi;
            bitis = simdi.AddHours(1);
        }
        else
        {
            var gun = DateTime.TryParseExact(Metin("tarih"), "yyyy-MM-dd", CultureInfo.InvariantCulture,
                                             DateTimeStyles.None, out var t) ? t.Date : DateTime.Today;

            if (!TimeSpan.TryParse(Metin("baslangic"), CultureInfo.InvariantCulture, out var bas))
                throw new IsKuraliException("Rezervasyonun başlangıç saatini yazın. Örnek: yarın 14-18 arası");
            baslangic = gun + bas;
            bitis = TimeSpan.TryParse(Metin("bitis"), CultureInfo.InvariantCulture, out var bit)
                ? gun + bit
                : baslangic.AddHours(2);   // bitiş yazılmadıysa 2 saat

            if (bitis <= baslangic)
                throw new IsKuraliException("Bitiş saati başlangıçtan sonra olmalı.");
            if (baslangic < simdi)
                throw new IsKuraliException($"{baslangic:dd.MM HH:mm} geçmişte kalıyor. Şimdi oturtmak için 'şimdi masaya oturt' yazın.");
        }

        return new IslemIstegi(tur, Metin("uye"), baslangic, bitis, Metin("salon"), Evet("camKenari"), Evet("priz"));
    }

    /// <summary>İsteğe uyan üyeyi ve uygun masaları bulur.</summary>
    public IslemPlani Planla(IslemIstegi istek)
    {
        if (string.IsNullOrWhiteSpace(istek.UyeAdi))
            throw new IsKuraliException("İstekte üye adı bulamadım. Örnek: Ali Yılmaz'a yarın 14-18 arası masa ayır");

        var uye = UyeBul(istek.UyeAdi);
        var masalar = new MasaService().TumMasalar();

        if (istek.Salon is { } salon)
        {
            var salondakiler = masalar.Where(m => (m.Salon?.Ad ?? "").Contains(salon, StringComparison.OrdinalIgnoreCase)).ToList();
            if (salondakiler.Count == 0)
                throw new IsKuraliException($"'{salon}' adında bir salon bulamadım.");
            masalar = salondakiler;
        }
        if (istek.CamKenari) masalar = masalar.Where(m => m.CamKenari).ToList();
        if (istek.Priz) masalar = masalar.Where(m => m.PrizVar).ToList();

        var aktif = new OturumService().AktifOturumlar();
        var cakisanlar = new RezervasyonService().Listele(istek.Baslangic.Date, istek.Bitis.Date.AddDays(1))
            .Where(r => r.Durum == RezervasyonDurumu.Bekliyor && r.UyeId != uye.Id && r.CakisiyorMu(istek.Baslangic, istek.Bitis))
            .Select(r => r.MasaId).ToHashSet();

        bool Musait(Masa m)
        {
            if (cakisanlar.Contains(m.Id)) return false;
            var oturum = aktif.FirstOrDefault(o => o.MasaId == m.Id);
            if (oturum is null) return true;
            if (istek.Tur == IslemTuru.Giris) return false;
            // Rezervasyon: masadaki kişi o saate kadar kalkmış olacak mı?
            var doluBitis = oturum.PlanlananBitis ?? DateTime.Now.AddHours(1);
            return doluBitis <= istek.Baslangic;
        }

        var uygunlar = masalar.Where(Musait)
            .OrderBy(m => m.SalonId)
            .ThenBy(m => int.TryParse(m.MasaNo, out var n) ? n : int.MaxValue)
            .ToList();

        if (uygunlar.Count == 0)
            throw new IsKuraliException("Bu koşullara uyan boş masa bulamadım. Salonu ya da saati değiştirmeyi deneyin.");

        return new IslemPlani(istek, uye, uygunlar);
    }

    /// <summary>Görevli onayladıktan sonra işlemi yapar. Kurallar ilgili serviste kontrol edilir.</summary>
    public string Uygula(IslemPlani plan, Masa masa)
    {
        var istek = plan.Istek;
        if (istek.Tur == IslemTuru.Giris)
        {
            var oturum = new OturumService().GirisYap(plan.Uye.Id, masa.Id);
            return oturum.PlanlananBitis is { } b
                ? $"{plan.Uye.AdSoyad} masa {masa.MasaNo}'a oturtuldu. Masa {b:dd.MM HH:mm}'e kadar ayrıldı."
                : $"{plan.Uye.AdSoyad} masa {masa.MasaNo}'a oturtuldu (saatlik).";
        }

        new RezervasyonService().Olustur(plan.Uye.Id, masa.Id, istek.Baslangic, istek.Bitis, "Asistan ile oluşturuldu");
        return $"{plan.Uye.AdSoyad} için masa {masa.MasaNo} rezerve edildi: {GunMetni(istek.Baslangic)} {istek.Baslangic:HH:mm}-{istek.Bitis:HH:mm}.";
    }

    private static Uye UyeBul(string ad)
    {
        var parcalar = ad.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var adaylar = new UyeService().Ara(parcalar[0]);

        var eslesen = adaylar.Where(u => u.AdSoyad.Contains(ad, StringComparison.CurrentCultureIgnoreCase)).ToList();
        if (eslesen.Count == 0)
            eslesen = adaylar.Where(u => parcalar.All(p => u.AdSoyad.Contains(p, StringComparison.CurrentCultureIgnoreCase))).ToList();

        return eslesen.Count switch
        {
            1 => eslesen[0],
            0 => throw new IsKuraliException($"'{ad}' adında bir üye bulamadım."),
            _ => throw new IsKuraliException(
                $"Birden fazla üye eşleşti: {string.Join(", ", eslesen.Take(5).Select(u => u.AdSoyad))}. Ad soyadı tam yazın.")
        };
    }

    /// <summary>Model bazen JSON'un etrafına metin ekler; sadece süslü parantez arasını alır.</summary>
    private static string JsonAyikla(string metin)
    {
        int bas = metin.IndexOf('{');
        int son = metin.LastIndexOf('}');
        return bas >= 0 && son > bas ? metin[bas..(son + 1)] : metin;
    }

    public static string GunMetni(DateTime t) =>
        t.Date == DateTime.Today ? "Bugün"
        : t.Date == DateTime.Today.AddDays(1) ? "Yarın"
        : t.ToString("dd.MM dddd", Tr);
}