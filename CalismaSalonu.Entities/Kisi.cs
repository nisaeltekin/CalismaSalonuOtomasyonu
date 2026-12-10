using System.Text.RegularExpressions;

namespace CalismaSalonu.Entities;

/// <summary>
/// Üye ve Personel'in ortak atası. Doğrudan nesnesi oluşturulamaz (abstract).
/// Alanlar private tutulur, property set bloklarında doğrulama yapılır (kapsülleme).
/// </summary>
public abstract class Kisi : BaseEntity
{
    private string _ad = string.Empty;
    private string _soyad = string.Empty;
    private string _telefon = string.Empty;
    private string? _eposta;

    public string Ad
    {
        get => _ad;
        set => _ad = BosOlamaz(value, "Ad");
    }

    public string Soyad
    {
        get => _soyad;
        set => _soyad = BosOlamaz(value, "Soyad");
    }

    public string Telefon
    {
        get => _telefon;
        set
        {
            // Boşluk, tire, parantez gibi karakterleri temizle, sadece rakam kalsın
            var temiz = Regex.Replace(value ?? string.Empty, @"\D", "");
            if (temiz.Length is < 10 or > 11)
                throw new ArgumentException("Telefon numarası 10 veya 11 haneli olmalıdır.");
            _telefon = temiz;
        }
    }

    public string? Eposta
    {
        get => _eposta;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                _eposta = null; // e-posta zorunlu değil
                return;
            }
            if (!Regex.IsMatch(value.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new ArgumentException("Geçerli bir e-posta adresi giriniz.");
            _eposta = value.Trim();
        }
    }

    /// <summary>Hesaplanan alan, veritabanına kaydedilmez.</summary>
    public string AdSoyad => $"{Ad} {Soyad}";

    /// <summary>Her alt sınıf kendi rol açıklamasını vermek ZORUNDA (abstract).</summary>
    public abstract string RolAciklamasi { get; }

    protected static string BosOlamaz(string? deger, string alanAdi)
    {
        if (string.IsNullOrWhiteSpace(deger))
            throw new ArgumentException($"{alanAdi} boş bırakılamaz.");
        return deger.Trim();
    }

    public override string ToString() => $"{AdSoyad} ({RolAciklamasi})";
}