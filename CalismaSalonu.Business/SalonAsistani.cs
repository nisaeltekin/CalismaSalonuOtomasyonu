using System.Text;
using CalismaSalonu.DataAccess;
using CalismaSalonu.Entities;

namespace CalismaSalonu.Business;

/// <summary>Görevlinin sorularını salonun güncel verisine bakarak cevaplayan asistan.</summary>
public class SalonAsistani
{
    private const int GecmisLimiti = 6;
    private readonly IYapayZekaServisi _ai;

    public SalonAsistani(IYapayZekaServisi ai) => _ai = ai;

    private const string Kurallar = """
        Sen bir çalışma salonunun yönetim asistanısın. Görevliye Türkçe, kısa ve net cevap ver.
        Sadece aşağıdaki SALON VERİSİ'ne dayan. Veride olmayan bir bilgiyi uydurma, "Bu bilgi elimde yok" de.
        İsimleri ve sayıları veriden aynen al. Markdown kullanma, düz metin yaz. En fazla 6-8 cümle.
        Veritabanında değişiklik yapamazsın. Masa ayırma gibi işlemler için görevliye
        "Ali Yılmaz'a yarın 14-18 arası masa ayır" gibi yazmasını söyle.
        """;

    public async Task<string> SorAsync(string soru, IReadOnlyList<SohbetMesaji> gecmis, CancellationToken iptal = default)
    {
        var mesajlar = new List<SohbetMesaji>
        {
            new("system", Kurallar + "\n\nSALON VERİSİ:\n" + VeriOzetiOlustur())
        };
        mesajlar.AddRange(gecmis.TakeLast(GecmisLimiti));
        mesajlar.Add(new("user", soru));

        return Temizle(await _ai.GonderAsync(mesajlar, iptal: iptal));
    }

    /// <summary>Yapay zekaya gönderilen güncel salon özeti.</summary>
    public static string VeriOzetiOlustur()
    {
        var simdi = DateTime.Now;
        var bugun = DateTime.Today;
        var sb = new StringBuilder();
        sb.AppendLine($"Şu an: {simdi:dd.MM.yyyy dddd HH:mm}");

        // Masalar
        var masalar = new MasaService().TumMasalar();
        var aktif = new OturumService().AktifOturumlar();
        var doluIdler = aktif.Select(o => o.MasaId).ToHashSet();
        sb.AppendLine($"Masalar: toplam {masalar.Count}, dolu {doluIdler.Count}, boş {masalar.Count - doluIdler.Count}");
        foreach (var g in masalar.GroupBy(m => m.Salon?.Ad ?? "Salon"))
            sb.AppendLine($"- {g.Key}: {g.Count()} masa, {g.Count(m => doluIdler.Contains(m.Id))} dolu, " +
                          $"boş cam kenarı {g.Count(m => m.CamKenari && !doluIdler.Contains(m.Id))}");

        // Salondakiler
        sb.AppendLine("Şu an salonda olanlar:");
        if (aktif.Count == 0) sb.AppendLine("- Kimse yok");
        foreach (var o in aktif.OrderBy(o => o.GirisZamani).Take(40))
            sb.AppendLine($"- {o.Uye?.AdSoyad}, masa {o.Masa?.MasaNo}, giriş {o.GirisZamani:HH:mm}" +
                          (o.PlanlananBitis is { } b ? $", paketle {b:dd.MM HH:mm}'e kadar" : ", saatlik"));

        // Rezervasyonlar (bugün ve yarın)
        var rezervasyonlar = new RezervasyonService().Listele(bugun, bugun.AddDays(2))
            .Where(r => r.Durum == RezervasyonDurumu.Bekliyor && r.BitisZamani > simdi)
            .OrderBy(r => r.BaslangicZamani).ToList();
        sb.AppendLine("Bekleyen rezervasyonlar (bugün ve yarın):");
        if (rezervasyonlar.Count == 0) sb.AppendLine("- Yok");
        foreach (var r in rezervasyonlar.Take(30))
            sb.AppendLine($"- {r.BaslangicZamani:dd.MM HH:mm}-{r.BitisZamani:HH:mm} {r.Uye?.AdSoyad}, masa {r.Masa?.MasaNo}");

        // Bitmek üzere olan paketler
        var bitecekler = new UyeAbonelikRepository().GetirBitmekUzereOlanlar(3);
        sb.AppendLine("Paketi 3 gün içinde bitecek üyeler:");
        if (bitecekler.Count == 0) sb.AppendLine("- Yok");
        foreach (var a in bitecekler.Take(20))
            sb.AppendLine($"- {a.Uye?.AdSoyad ?? "Üye #" + a.UyeId}: {a.Paket?.Ad}, bitiş {a.BitisTarihi:dd.MM HH:mm}");

        // Gelir
        var rapor = new RaporService();
        decimal bugunGelir = rapor.Odemeler(bugun, bugun.AddDays(1)).Sum(o => o.Tutar);
        decimal haftaGelir = rapor.Odemeler(bugun.AddDays(-6), bugun.AddDays(1)).Sum(o => o.Tutar);
        sb.AppendLine($"Gelir: bugün {bugunGelir:N2} TL, son 7 gün {haftaGelir:N2} TL");

        // Paketler ve üye sayısı
        sb.AppendLine("Paketler:");
        foreach (var p in new PaketService().Listele())
            sb.AppendLine($"- {p.Ad}: {p.Fiyat:N0} TL" + (p is SureliPaket s ? $" ({s.GunSayisi} gün)" : " (saat başı)"));
        sb.AppendLine($"Kayıtlı üye sayısı: {new UyeService().Listele().Count}");

        return sb.ToString();
    }

    /// <summary>Modelin bazen eklediği markdown işaretlerini temizler.</summary>
    public static string Temizle(string metin) =>
        metin.Replace("**", "").Replace("##", "").Replace("# ", "").Trim();
}