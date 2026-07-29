using System.Net.Http.Json;
using System.Text.Json;

namespace SpeechApp.Shared.Services
{
    public class FaturaVerisi
    {
        public string Musteri { get; set; } = "Belirtilmedi";
        public string Urun { get; set; } = "Belirtilmedi";
        public int Adet { get; set; } = 0;                 
        public decimal Fiyat { get; set; } = 0;              
    }

    public class FaturaServisi
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey = "REPLACE_ME";

        public event EventHandler<string>? OnSpeechUpdated;

        public FaturaServisi(HttpClient httpClient) => _httpClient = httpClient;

        public async Task<FaturaVerisi> KonusmayiIsleAsync(string metin)
        {
            OnSpeechUpdated?.Invoke(this, metin);
            return await ParcalaAsync(metin);
        }

        public async Task<FaturaVerisi> ParcalaAsync(string metin)
        {
            var url = "https://api.groq.com/openai/v1/chat/completions";
            var requestBody = new
            {
                model = "llama-3.3-70b-versatile",
                messages = new[] {
                    new {
                        role = "user",
content = $"Metni analiz et ve SADECE VE SADECE ham JSON döndür. Başında veya sonunda açıklama, selamlama veya kod bloğu işareti koyma: {metin}. Format: {{\"Musteri\":\"\",\"Urun\":\"\",\"Adet\":0,\"Fiyat\":0}}"                    }
                }
            };

            var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Add("Authorization", $"Bearer {_apiKey}");
            request.Content = JsonContent.Create(requestBody);

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"API Hatası ({response.StatusCode}): {errorContent}");
            }

            var result = await response.Content.ReadFromJsonAsync<JsonElement>();
            var content = result.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();

            content = content?.Replace("```json", "").Replace("```", "").Trim();

            try
            {
                return JsonSerializer.Deserialize<FaturaVerisi>(content) ?? new FaturaVerisi();
            }
            catch
            {
                return new FaturaVerisi();
            }
        }
    }
}