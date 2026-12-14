using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using CalismaSalonu.DataAccess;

namespace CalismaSalonu.Business;

/// <summary>Sohbetteki tek bir mesaj. Rol: "system", "user" veya "assistant".</summary>
public record SohbetMesaji(string Rol, string Icerik);

/// <summary>Yapay zeka sağlayıcısından bağımsız arayüz (Ollama yerine başka bir servis takılabilir).</summary>
public interface IYapayZekaServisi
{
    Task<string> GonderAsync(IEnumerable<SohbetMesaji> mesajlar, bool jsonCikti = false, CancellationToken iptal = default);

    /// <summary>Servis şu an cevap verebilir durumda mı? (durum çubuğundaki gösterge için)</summary>
    Task<bool> HazirMiAsync();
}

/// <summary>Bilgisayarda çalışan Ollama üzerinden yerel dil modeli.</summary>
public class OllamaServisi : IYapayZekaServisi
{
    private static readonly HttpClient Istemci = new() { Timeout = TimeSpan.FromMinutes(3) };
    private static readonly JsonSerializerOptions JsonAyar = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly string _model;
    private readonly string _adres;

    /// <summary>Model ve adresi appsettings.json'dan okur; tanımlı değilse varsayılanları kullanır.</summary>
    public OllamaServisi()
        : this(BaglantiAyarlari.Ayar("Ollama:Model") ?? "gemma4:e4b",
               BaglantiAyarlari.Ayar("Ollama:Adres") ?? "http://localhost:11434")
    { }

    public OllamaServisi(string model, string adres)
    {
        _model = model;
        _adres = adres.TrimEnd('/');
    }

    public async Task<bool> HazirMiAsync()
    {
        try
        {
            using var zamanAsimi = new CancellationTokenSource(TimeSpan.FromSeconds(3));
            using var yanit = await Istemci.GetAsync($"{_adres}/api/tags", zamanAsimi.Token);
            return yanit.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<string> GonderAsync(IEnumerable<SohbetMesaji> mesajlar, bool jsonCikti = false, CancellationToken iptal = default)
    {
        var istek = new OllamaIstek(
            _model,
            mesajlar.Select(m => new OllamaMesaj(m.Rol, m.Icerik)).ToList(),
            Stream: false,
            Format: jsonCikti ? "json" : null,
            Options: new OllamaSecenek(0.3, 8192),
            Think: false,
            KeepAlive: "30m");

        try
        {
            using var yanit = await Istemci.PostAsJsonAsync($"{_adres}/api/chat", istek, JsonAyar, iptal);
            if (!yanit.IsSuccessStatusCode)
                throw new IsKuraliException(
                    $"Yapay zeka hata döndürdü ({(int)yanit.StatusCode}). '{_model}' modeli yüklü mü? (ollama list)");

            var sonuc = await yanit.Content.ReadFromJsonAsync<OllamaYanit>(JsonAyar, iptal);
            var icerik = sonuc?.Message?.Content?.Trim();
            if (string.IsNullOrEmpty(icerik))
                throw new IsKuraliException("Yapay zeka boş cevap döndürdü. Lütfen tekrar deneyin.");
            return icerik;
        }
        catch (HttpRequestException)
        {
            throw new IsKuraliException("Yapay zeka servisine ulaşılamadı. Ollama'nın açık olduğundan emin olun.");
        }
        catch (TaskCanceledException) when (!iptal.IsCancellationRequested)
        {
            throw new IsKuraliException("Yapay zeka çok uzun sürede cevap vermedi. Lütfen tekrar deneyin.");
        }
    }

    // Ollama /api/chat istek ve yanıt modelleri
    private record OllamaMesaj(string Role, string Content);
    private record OllamaSecenek(double Temperature, [property: JsonPropertyName("num_ctx")] int NumCtx);
    private record OllamaIstek(string Model, List<OllamaMesaj> Messages, bool Stream, string? Format, OllamaSecenek Options, bool Think,
                           [property: JsonPropertyName("keep_alive")] string KeepAlive);
    private record OllamaYanit(OllamaMesaj? Message);
}