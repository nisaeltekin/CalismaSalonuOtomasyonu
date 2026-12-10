using System.Security.Cryptography;
using System.Text;

namespace CalismaSalonu.Business;

/// <summary>Şifreler veritabanında düz metin değil, SHA-256 özeti olarak saklanır.</summary>
public static class SifreHelper
{
    public static string HashOlustur(string sifre)
    {
        if (string.IsNullOrWhiteSpace(sifre) || sifre.Length < 6)
            throw new IsKuraliException("Şifre en az 6 karakter olmalıdır.");
        return Hesapla(sifre);
    }

    public static bool Dogrula(string sifre, string hash) =>
        !string.IsNullOrEmpty(sifre) && Hesapla(sifre) == hash;

    private static string Hesapla(string sifre) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(sifre))).ToLowerInvariant();
}