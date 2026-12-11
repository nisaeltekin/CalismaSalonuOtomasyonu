using Microsoft.Extensions.Configuration;

namespace CalismaSalonu.DataAccess;

/// <summary>
/// Uygulama ayarlarını appsettings.json dosyasından okur.
/// Bağlantı dizesi ve ortam ayarları koda gömülmez ve repoya yüklenmez (föy kuralı).
/// </summary>
public static class BaglantiAyarlari
{
    private const string DosyaAdi = "appsettings.json";
    private static IConfigurationRoot? _config;
    private static string? _baglantiDizesi;

    public static string BaglantiDizesi => _baglantiDizesi ??=
        Config.GetConnectionString("CalismaSalonu")
        ?? throw new InvalidOperationException(
            "appsettings.json içinde 'ConnectionStrings:CalismaSalonu' tanımlı değil.");

    /// <summary>Bir ayarı okur (örn. "Ollama:Model"). Tanımlı değilse null döner.</summary>
    public static string? Ayar(string anahtar) => Config[anahtar];

    private static IConfigurationRoot Config => _config ??= Yukle();

    private static IConfigurationRoot Yukle()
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

        return new ConfigurationBuilder()
            .SetBasePath(klasor)
            .AddJsonFile(DosyaAdi, optional: false)
            .Build();
    }
}