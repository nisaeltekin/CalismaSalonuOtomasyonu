using CalismaSalonu.Entities;

namespace CalismaSalonu.UI;

public enum MasaDurumu { Bos, Dolu, Rezerve }

/// <summary>
/// Plan koordinatlarını ekran piksellerine (ve tersine) çevirir.
/// Yatay ve dikey ölçek ayrıdır, böylece plan alanın tamamını kaplar.
/// </summary>
public sealed class PlanDonusumu
{
    public float OlcekX { get; }
    public float OlcekY { get; }
    public float KaymaX { get; }
    public float KaymaY { get; }

    /// <summary>Yazı boyutları için küçük olan ölçek kullanılır (yazılar taşmasın).</summary>
    public float Olcek => Math.Min(OlcekX, OlcekY);

    public PlanDonusumu(float olcekX, float olcekY, float kaymaX, float kaymaY)
    {
        OlcekX = olcekX;
        OlcekY = olcekY;
        KaymaX = kaymaX;
        KaymaY = kaymaY;
    }

    public PointF Nokta(float x, float y) => new(KaymaX + x * OlcekX, KaymaY + y * OlcekY);

    public RectangleF Dikdortgen(float x, float y, float genislik, float yukseklik) =>
        new(KaymaX + x * OlcekX, KaymaY + y * OlcekY, genislik * OlcekX, yukseklik * OlcekY);

    public PointF PlanNoktasi(Point ekran) => new((ekran.X - KaymaX) / OlcekX, (ekran.Y - KaymaY) / OlcekY);

    public Font Yazi(float planBoyutu, FontStyle stil = FontStyle.Regular) =>
        new("Segoe UI", Math.Max(7f, planBoyutu * Olcek), stil, GraphicsUnit.Pixel);
}

/// <summary>
/// Salon planında çizilen her şeyin soyut atası.
/// Her alt sınıf kendini farklı çizer (çok biçimlilik); kontrol sadece Ciz() çağırır.
/// </summary>
public abstract class CizimOgesi
{
    protected static readonly StringFormat Ortala = new()
    {
        Alignment = StringAlignment.Center,
        LineAlignment = StringAlignment.Center
    };

    /// <summary>Çizim sırası: küçük olan önce çizilir (zemin en altta, masalar en üstte).</summary>
    public abstract int Katman { get; }

    /// <summary>Öğenin plan üzerindeki kapladığı alan.</summary>
    public abstract RectangleF Sinirlar { get; }

    /// <summary>
    /// Salonun dış çerçevesini oluşturan öğe mi? (zemin, duvar, pencere)
    /// Plan, bu öğeler ekranın kenarlarına tam oturacak şekilde ölçeklenir.
    /// </summary>
    public virtual bool YapiOgesi => false;

    public abstract void Ciz(Graphics g, PlanDonusumu d);

    /// <summary>Veritabanındaki plan öğesinden uygun çizim nesnesini üretir (fabrika metodu).</summary>
    public static CizimOgesi Olustur(PlanOgesi o) => o.Tur switch
    {
        PlanOgesiTuru.Zemin => new DolguOgesi(o, Color.FromArgb(250, 248, 243), null, 0),
        PlanOgesiTuru.Duvar => new DolguOgesi(o, Color.FromArgb(118, 116, 110), null, 3),
        PlanOgesiTuru.Pencere => new DolguOgesi(o, Color.FromArgb(120, 176, 232), null, 3),
        PlanOgesiTuru.Kapi => new KapiOgesi(o),
        PlanOgesiTuru.Oda => new OdaOgesi(o),
        _ => new EtiketOgesi(o)
    };
}

/// <summary>Düz renkli dikdörtgen: zemin, duvar, pencere.</summary>
public class DolguOgesi : CizimOgesi
{
    private readonly PlanOgesi _oge;
    private readonly Color _dolgu;
    private readonly Color? _kenar;
    private readonly int _katman;

    public DolguOgesi(PlanOgesi oge, Color dolgu, Color? kenar, int katman)
    {
        _oge = oge;
        _dolgu = dolgu;
        _kenar = kenar;
        _katman = katman;
    }

    public override int Katman => _katman;
    public override bool YapiOgesi => true;
    public override RectangleF Sinirlar => new(_oge.X, _oge.Y, _oge.Genislik, _oge.Yukseklik);

    public override void Ciz(Graphics g, PlanDonusumu d)
    {
        var r = d.Dikdortgen(_oge.X, _oge.Y, _oge.Genislik, _oge.Yukseklik);
        using var firca = new SolidBrush(_dolgu);
        g.FillRectangle(firca, r);
        if (_kenar is { } kenar)
        {
            using var kalem = new Pen(kenar);
            g.DrawRectangle(kalem, r.X, r.Y, r.Width, r.Height);
        }
    }
}

/// <summary>Kapı: turuncu dikdörtgen, varsa adı kapının içine dikey yazılır.</summary>
public class KapiOgesi : CizimOgesi
{
    private readonly PlanOgesi _oge;

    public KapiOgesi(PlanOgesi oge) => _oge = oge;

    public override int Katman => 4;
    public override RectangleF Sinirlar => new(_oge.X, _oge.Y, _oge.Genislik, _oge.Yukseklik);

    public override void Ciz(Graphics g, PlanDonusumu d)
    {
        var r = d.Dikdortgen(_oge.X, _oge.Y, _oge.Genislik, _oge.Yukseklik);
        using var firca = new SolidBrush(Color.FromArgb(240, 153, 123));
        g.FillRectangle(firca, r);

        if (string.IsNullOrEmpty(_oge.Metin)) return;

        // Yazıyı kapının ortasına, aşağıdan yukarıya doğru dikey yaz
        var oncekiDurum = g.Save();
        g.TranslateTransform(r.X + r.Width / 2, r.Y + r.Height / 2);
        g.RotateTransform(-90);

        using var yazi = new Font("Segoe UI", Math.Max(7f, Math.Min(r.Width * 0.5f, r.Height * 0.2f)),
                                  FontStyle.Bold, GraphicsUnit.Pixel);
        using var yaziFircasi = new SolidBrush(Color.FromArgb(113, 43, 19));
        g.DrawString(_oge.Metin, yazi, yaziFircasi, PointF.Empty, Ortala);

        g.Restore(oncekiDurum);
    }
}

/// <summary>Oda: çerçeveli alan; ilk satır (oda adı) kalın, ikinci satır (kapasite) normal yazılır.</summary>
public class OdaOgesi : CizimOgesi
{
    private readonly PlanOgesi _oge;

    public OdaOgesi(PlanOgesi oge) => _oge = oge;

    public override int Katman => 1;
    public override RectangleF Sinirlar => new(_oge.X, _oge.Y, _oge.Genislik, _oge.Yukseklik);

    public override void Ciz(Graphics g, PlanDonusumu d)
    {
        var r = d.Dikdortgen(_oge.X, _oge.Y, _oge.Genislik, _oge.Yukseklik);
        using var firca = new SolidBrush(Color.FromArgb(238, 236, 229));
        using var kalem = new Pen(Color.FromArgb(150, 148, 140), 1.5f);
        g.FillRectangle(firca, r);
        g.DrawRectangle(kalem, r.X, r.Y, r.Width, r.Height);

        if (string.IsNullOrEmpty(_oge.Metin)) return;

        var satirlar = _oge.Metin.Split('\n');
        using var baslikYazisi = d.Yazi(10f, FontStyle.Bold);
        using var altYazi = d.Yazi(8f);
        using var yaziFircasi = new SolidBrush(Color.FromArgb(68, 68, 65));

        float x = r.X + 6 * d.OlcekX;
        float ortaY = r.Y + r.Height / 2;
        float baslikH = baslikYazisi.GetHeight(g);
        float altH = satirlar.Length > 1 ? altYazi.GetHeight(g) : 0;
        float y = ortaY - (baslikH + altH) / 2;

        g.DrawString(satirlar[0], baslikYazisi, yaziFircasi, x, y);
        if (satirlar.Length > 1)
            g.DrawString(satirlar[1], altYazi, yaziFircasi, x, y + baslikH);
    }
}

/// <summary>Plan üzerindeki bilgi yazısı (ör. "Koridor", "Uzun masa 1").</summary>
public class EtiketOgesi : CizimOgesi
{
    private readonly PlanOgesi _oge;

    public EtiketOgesi(PlanOgesi oge) => _oge = oge;

    public override int Katman => 5;
    public override RectangleF Sinirlar => new(_oge.X - 30, _oge.Y - 5, 60, 10);

    public override void Ciz(Graphics g, PlanDonusumu d)
    {
        var merkez = d.Nokta(_oge.X, _oge.Y);
        using var yazi = d.Yazi(8f);
        using var firca = new SolidBrush(Color.FromArgb(120, 118, 112));
        g.DrawString(_oge.Metin, yazi, firca, merkez, Ortala);
    }
}

/// <summary>Tek kişilik masa + sandalye. Durumuna göre renklenir, üzerine gelince vurgulanır.</summary>
public class MasaOgesi : CizimOgesi
{
    /// <summary>Masalar plandaki boyutlarından %10 büyük çizilir (komşularla çakışmadan).</summary>
    private const float Buyutme = 1.1f;

    public static readonly Color BosRenk = Color.FromArgb(192, 221, 151);
    public static readonly Color DoluRenk = Color.FromArgb(247, 193, 193);
    public static readonly Color RezerveRenk = Color.FromArgb(250, 199, 117);
    public static readonly Color GunIciRezervasyonRenk = Color.FromArgb(230, 115, 20);

    public Masa Masa { get; }
    public Oturum? AktifOturum { get; }
    public Rezervasyon? YaklasanRezervasyon { get; }
    public bool Vurgulu { get; set; }

    /// <summary>Bugün ilerleyen saatlerde (1 saatten sonra) başlayacak bekleyen rezervasyonlar.</summary>
    public IReadOnlyList<Rezervasyon> GunIciRezervasyonlar { get; }

    public MasaOgesi(Masa masa, Rezervasyon? yaklasanRezervasyon, IEnumerable<Rezervasyon>? gunIciRezervasyonlar = null)
    {
        Masa = masa;
        AktifOturum = masa.Oturumlar.FirstOrDefault(o => o.DevamEdiyorMu);
        YaklasanRezervasyon = yaklasanRezervasyon;
        GunIciRezervasyonlar = (gunIciRezervasyonlar ?? Enumerable.Empty<Rezervasyon>())
            .OrderBy(r => r.BaslangicZamani)
            .ToList();
    }

    public MasaDurumu Durum =>
        AktifOturum is not null ? MasaDurumu.Dolu
        : YaklasanRezervasyon is not null ? MasaDurumu.Rezerve
        : MasaDurumu.Bos;

    public override int Katman => 6;

    private float Kenar => Masa.Boyut * Buyutme;

    public override RectangleF Sinirlar
    {
        get
        {
            float yari = Kenar / 2f + Kenar * 0.34f;   // masa + sandalye
            return new(Masa.X - yari, Masa.Y - yari, yari * 2, yari * 2);
        }
    }

    public bool IcerirMi(PointF planNoktasi) =>
        Math.Abs(planNoktasi.X - Masa.X) <= Kenar / 2f &&
        Math.Abs(planNoktasi.Y - Masa.Y) <= Kenar / 2f;

    private (Color dolgu, Color kenar) Renkler => Durum switch
    {
        MasaDurumu.Dolu => (DoluRenk, Color.FromArgb(163, 45, 45)),
        MasaDurumu.Rezerve => (RezerveRenk, Color.FromArgb(133, 79, 11)),
        _ => (BosRenk, Color.FromArgb(59, 109, 17))
    };

    public override void Ciz(Graphics g, PlanDonusumu d)
    {
        var merkez = d.Nokta(Masa.X, Masa.Y);
        float w = Kenar * d.OlcekX;   // masa genişliği (ekranda)
        float h = Kenar * d.OlcekY;   // masa yüksekliği (ekranda)
        var (dolgu, kenar) = Renkler;

        // Sandalye yön vektörü: 0° = yukarı, 90° = sağ, 180° = aşağı, 270° = sol.
        // Masalar kare çizildiği için çapraz yönler (yuvarlak masalardaki 72°, 144° ...) en yakın
        // ana yöne yuvarlanır; böylece sandalye masanın kenarına ortalı ve düzgün oturur.
        int cizimYonu = (int)(Math.Round(Masa.SandalyeYonu / 90.0) * 90) % 360;
        double radyan = cizimYonu * Math.PI / 180;
        float yonX = (float)Math.Sin(radyan);
        float yonY = -(float)Math.Cos(radyan);
        bool dikeyYon = Math.Abs(yonY) >= Math.Abs(yonX);

        float sandalyeG = dikeyYon ? w * 0.6f : w * 0.18f;
        float sandalyeH = dikeyYon ? h * 0.18f : h * 0.6f;
        float sandalyeX = merkez.X + yonX * (w / 2 + w * 0.17f);
        float sandalyeY = merkez.Y + yonY * (h / 2 + h * 0.17f);

        using (var sandalye = new SolidBrush(Color.FromArgb(150, 148, 140)))
            g.FillRectangle(sandalye, sandalyeX - sandalyeG / 2, sandalyeY - sandalyeH / 2, sandalyeG, sandalyeH);

        var masaAlani = new RectangleF(merkez.X - w / 2, merkez.Y - h / 2, w, h);
        using (var dolguFircasi = new SolidBrush(dolgu))
            g.FillRectangle(dolguFircasi, masaAlani);

        using (var kalem = new Pen(Vurgulu ? Color.FromArgb(24, 95, 165) : kenar, Vurgulu ? 2.5f : 1f))
            g.DrawRectangle(kalem, masaAlani.X, masaAlani.Y, masaAlani.Width, masaAlani.Height);

        // Bugün ilerleyen saatlerde rezervasyonu varsa sağ üst köşeye turuncu üçgen
        if (GunIciRezervasyonlar.Count > 0)
        {
            float boy = Math.Min(w, h) * 0.38f;
            float sag = masaAlani.Right;
            float ust = masaAlani.Top;
            using var isaret = new SolidBrush(GunIciRezervasyonRenk);
            g.FillPolygon(isaret, new[]
            {
                new PointF(sag - boy, ust),
                new PointF(sag, ust),
                new PointF(sag, ust + boy)
            });
        }

        using var yazi = new Font("Segoe UI", Math.Max(7f, Math.Min(w, h) * 0.46f), FontStyle.Bold, GraphicsUnit.Pixel);
        using var yaziFircasi = new SolidBrush(Color.FromArgb(40, 40, 38));
        g.DrawString(Masa.MasaNo, yazi, yaziFircasi, merkez, Ortala);
    }

    /// <summary>Tek günlük rezervasyonda sadece saatleri, çok günlüde tarihleri de yazar.</summary>
    private static string RezervasyonMetni(Rezervasyon r) =>
        r.BaslangicZamani.Date == r.BitisZamani.Date
            ? $"Rezerve: {r.Uye?.AdSoyad}  •  {r.BaslangicZamani:HH:mm} - {r.BitisZamani:HH:mm}"
            : $"Rezerve: {r.Uye?.AdSoyad}  •  {r.BaslangicZamani:dd.MM HH:mm} - {r.BitisZamani:dd.MM dddd HH:mm}";

    public string IpucuMetni()
    {
        var satirlar = new List<string> { $"Masa {Masa.MasaNo}  ({Masa.Grup})" };

        satirlar.Add(Durum switch
        {
            MasaDurumu.Dolu when AktifOturum!.PlanlananBitis is { } bitis =>
                $"Dolu: {AktifOturum.Uye.AdSoyad}  •  {bitis:dd.MM dddd HH:mm}'e kadar ayrıldı",
            MasaDurumu.Dolu =>
                $"Dolu: {AktifOturum!.Uye.AdSoyad}  •  {(int)AktifOturum.Sure.TotalHours:00}:{AktifOturum.Sure.Minutes:00} (saatlik)",
            MasaDurumu.Rezerve => RezervasyonMetni(YaklasanRezervasyon!),
            _ => "Boş"
        });

        foreach (var r in GunIciRezervasyonlar)
            satirlar.Add($"Bugün {r.BaslangicZamani:HH:mm} - {r.BitisZamani:HH:mm} arası rezervasyonu var");

        var ozellikler = new List<string>();
        if (Masa.PrizVar) ozellikler.Add("Priz var");
        if (Masa.CamKenari) ozellikler.Add("Cam kenarı");
        if (ozellikler.Count > 0)
            satirlar.Add(string.Join("  •  ", ozellikler));

        satirlar.Add(Durum == MasaDurumu.Dolu ? "Çıkış için tıklayın" : "Giriş için tıklayın");
        return string.Join("\n", satirlar);
    }
}