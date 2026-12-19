using CalismaSalonu.Entities;

namespace CalismaSalonu.Business;

public record PaketMaliyeti(string PaketAdi, decimal Tutar, string Hesap);

public record PaketAnalizi(string UyeAdi, int OturumSayisi, double ToplamSaat, int GelinenGun, List<PaketMaliyeti> Maliyetler)
{
    public PaketMaliyeti? EnUygun => Maliyetler.OrderBy(m => m.Tutar).FirstOrDefault();
}

/// <summary>
/// Üyenin son 30 günlük kullanımını her paketle ayrı ayrı fiyatlar (hesap programda yapılır),
/// yapay zeka sadece sonucu görevliye açıklar.
/// </summary>
public class PaketDanismani
{
    public const int AnalizGunu = 30;
    private readonly IYapayZekaServisi _ai;

    public PaketDanismani(IYapayZekaServisi ai) => _ai = ai;

    public PaketAnalizi Hesapla(int uyeId)
    {
        var simdi = DateTime.Now;
        var uye = new UyeService().Getir(uyeId);
        var oturumlar = new OturumService().TarihAraliginda(simdi.AddDays(-AnalizGunu), simdi)
            .Where(o => o.UyeId == uyeId).ToList();

        var saatler = oturumlar.Select(o => ((o.CikisZamani ?? simdi) - o.GirisZamani).TotalHours).ToList();
        var gunler = oturumlar.Select(o => o.GirisZamani.Date).Distinct().OrderBy(g => g).ToList();

        var maliyetler = new List<PaketMaliyeti>();
        foreach (var paket in new PaketService().Listele())
        {
            if (paket is SureliPaket sureli && sureli.GunSayisi > 0)
            {
                // Gelinen günleri en az sayıda paketle kapla
                int adet = 0;
                var kapsamSonu = DateTime.MinValue;
                foreach (var gun in gunler)
                {
                    if (gun < kapsamSonu) continue;
                    adet++;
                    kapsamSonu = gun.AddDays(sureli.GunSayisi);
                }
                maliyetler.Add(new PaketMaliyeti(paket.Ad, adet * paket.Fiyat, $"{adet} adet x {paket.Fiyat:N0} TL"));
            }
            else
            {
                int saat = saatler.Sum(h => Math.Max(1, (int)Math.Ceiling(h)));
                maliyetler.Add(new PaketMaliyeti(paket.Ad, saat * paket.Fiyat, $"{saat} saat x {paket.Fiyat:N0} TL"));
            }
        }

        return new PaketAnalizi(uye.AdSoyad, oturumlar.Count, Math.Round(saatler.Sum(), 1), gunler.Count,
                                maliyetler.OrderBy(m => m.Tutar).ToList());
    }

    public async Task<string> AciklaAsync(PaketAnalizi analiz, CancellationToken iptal = default)
    {
        if (analiz.OturumSayisi == 0)
            return $"{analiz.UyeAdi} son {AnalizGunu} günde salona hiç gelmemiş. Öneri için yeterli veri yok.";
        if (analiz.Maliyetler.Count == 0)
            return "Tanımlı paket bulunamadı.";

        // Karar programda verilir; model yalnızca bu sonucu açıklar
        var enUygun = analiz.Maliyetler.First();
        var enPahali = analiz.Maliyetler.Last();
        var tasarruf = enPahali.Tutar - enUygun.Tutar;

        var veri = $"Üye: {analiz.UyeAdi}\n" +
                   $"Son {AnalizGunu} gün: {analiz.OturumSayisi} oturum, {analiz.GelinenGun} farklı gün, toplam {analiz.ToplamSaat} saat.\n" +
                   "Aynı kullanım her paketle ne kadar tutardı (ucuzdan pahalıya):\n" +
                   string.Join("\n", analiz.Maliyetler.Select(m => $"- {m.PaketAdi}: {m.Tutar:N0} TL ({m.Hesap})")) +
                   $"\n\nSONUÇ (program hesapladı): En uygun paket {enUygun.PaketAdi} ({enUygun.Tutar:N0} TL). " +
                   $"En pahalı seçenek {enPahali.PaketAdi} ({enPahali.Tutar:N0} TL). Tasarruf: {tasarruf:N0} TL.";

        const string talimat = """
            Sen bir çalışma salonunda görevliye paket önerisi açıklayan danışmansın.
            Kararı program verdi: SONUÇ satırındaki en uygun paketi öner, başka paket önerme.
            Sayıları değiştirme, yeni hesap yapma; tasarruf tutarını SONUÇ satırındaki gibi yaz.
            Kullanımı yalnızca verilen gün, oturum ve saat sayısıyla yorumla. Üyenin mesleği, hobisi,
            sporu veya verilerde olmayan herhangi bir özelliği hakkında tahmin yürütme.
            3 cümle, düz metin, Türkçe.
            """;

        var cevap = SalonAsistani.Temizle(await _ai.GonderAsync(new[]
        {
            new SohbetMesaji("system", talimat),
            new SohbetMesaji("user", veri)
        }, iptal: iptal));

        // Model yine de farklı bir paket önerirse programın sonucunu göster
        if (string.IsNullOrWhiteSpace(cevap) || !cevap.Contains(enUygun.PaketAdi, StringComparison.CurrentCultureIgnoreCase))
            cevap = $"{analiz.UyeAdi} son {AnalizGunu} günde {analiz.GelinenGun} farklı günde toplam {analiz.ToplamSaat} saat çalıştı. " +
                    $"Bu kullanım için en uygun seçenek {enUygun.PaketAdi} ({enUygun.Tutar:N0} TL). " +
                    (tasarruf > 0 ? $"{enPahali.PaketAdi} seçeneğine göre {tasarruf:N0} TL tasarruf sağlar." : "");

        return cevap;
    }
}