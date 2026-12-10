using Microsoft.Extensions.Configuration;

namespace CalismaSalonu.DataAccess;

/// <summary>
/// Bağlantı dizesini appsettings.json dosyasından okur.
/// Bağlantı dizesi koda gömülmez ve repoya yüklenmez (föy kuralı).
/// </summary>
public static class BaglantiAyarlari
{
    private const string DosyaAdi = "appsettings.json";
    private static string? _baglantiDizesi;

    public static string BaglantiDizesi => _baglantiDizesi ??= Oku();

    private static string Oku()
    {
        // Çalışma anında: programın klasörü (bin)
        // Tasarım anında (dotnet ef komutları): proje klasörü
        string[] adaylar =
        {
            AppContext.BaseDirectory,
            Directory.GetCurrentDirectory()
        };

        var klasor = adaylar.FirstOrDefault(k => File.Exists(Path.Combine(k, DosyaAdi)))
            ?? throw new FileNotFoundException(
                "appsettings.json bulunamadı. CalismaSalonu.UI klasöründeki appsettings.example.json " +
                "dosyasını kopyalayıp adını appsettings.json yapın.");

        var config = new ConfigurationBuilder()
            .SetBasePath(klasor)
            .AddJsonFile(DosyaAdi, optional: false)
            .Build();

        return config.GetConnectionString("CalismaSalonu")
            ?? throw new InvalidOperationException(
                "appsettings.json içinde 'ConnectionStrings:CalismaSalonu' tanımlı değil.");
    }
}