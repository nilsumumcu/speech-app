using System.Net.Http.Json;
using System.Text.Json;

namespace SpeechApp.Shared.Services;

public sealed class FaturaVerisi
{
    public string Musteri { get; set; } = "Belirtilmedi";
    public string Urun { get; set; } = "Belirtilmedi";
    public int Adet { get; set; }
    public decimal Fiyat { get; set; }
}

public sealed class FaturaServisi
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey =
        Environment.GetEnvironmentVariable("SPEECH_APP_GROQ_API_KEY") ?? string.Empty;
    private readonly string _endpoint =
        Environment.GetEnvironmentVariable("SPEECH_APP_AI_ENDPOINT")
        ?? "https://api.groq.com/openai/v1/chat/completions";

    public FaturaServisi(HttpClient httpClient) => _httpClient = httpClient;

    public event EventHandler<string>? OnSpeechUpdated;

    public async Task<FaturaVerisi> KonusmayiIsleAsync(string metin)
    {
        OnSpeechUpdated?.Invoke(this, metin);
        return await ParcalaAsync(metin);
    }

    public async Task<FaturaVerisi> ParcalaAsync(string metin)
    {
        if (string.IsNullOrWhiteSpace(_apiKey))
        {
            throw new InvalidOperationException(
                "Set SPEECH_APP_GROQ_API_KEY in the local environment before using AI parsing.");
        }

        var requestBody = new
        {
            model = "llama-3.3-70b-versatile",
            messages = new[]
            {
                new
                {
                    role = "user",
                    content = $"Metni analiz et ve yalnızca ham JSON döndür: {metin}. " +
                              "Format: {\"Musteri\":\"\",\"Urun\":\"\",\"Adet\":0,\"Fiyat\":0}"
                }
            }
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, _endpoint);
        request.Headers.Add("Authorization", $"Bearer {_apiKey}");
        request.Content = JsonContent.Create(requestBody);

        using var response = await _httpClient.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"AI provider returned HTTP {(int)response.StatusCode}.");
        }

        var result = await response.Content.ReadFromJsonAsync<JsonElement>();
        var content = result.GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString()
            ?.Replace("```json", string.Empty)
            .Replace("```", string.Empty)
            .Trim();

        try
        {
            return JsonSerializer.Deserialize<FaturaVerisi>(content ?? string.Empty)
                   ?? new FaturaVerisi();
        }
        catch (JsonException)
        {
            return new FaturaVerisi();
        }
    }
}
