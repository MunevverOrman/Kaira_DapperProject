using System.Net.Http;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

public class GeminiFashionService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public GeminiFashionService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _apiKey = configuration["Gemini:ApiKey"] ?? "";
    }

    public async Task<string> GetFashionAdviceAsync(string userPrompt)
    {
        if (string.IsNullOrWhiteSpace(_apiKey))
            return "HATA: Gemini ApiKey boş geliyor. appsettings.json kontrol et.";

        var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash-lite:generateContent?key={_apiKey}";


        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new { text = CreatePrompt(userPrompt) }
                    }
                }
            }
        };

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        HttpResponseMessage response;
        try
        {
            response = await _httpClient.PostAsync(url, content);
        }
        catch (Exception ex)
        {
            return "HATA: HTTP isteği atılamadı. " + ex.Message;
        }

        var responseJson = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            return $"HATA: {(int)response.StatusCode} - {response.ReasonPhrase}\n{responseJson}";
        }

        try
        {
            using var doc = JsonDocument.Parse(responseJson);

            if (!doc.RootElement.TryGetProperty("candidates", out var candidates) ||
                candidates.GetArrayLength() == 0)
            {
                return "HATA: Gemini candidates dönmedi.\nResponse:\n" + responseJson;
            }

            var text = candidates[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            return text ?? "HATA: Gemini text null döndü.";
        }
        catch (Exception ex)
        {
            return "HATA: Response parse edilemedi. " + ex.Message + "\nResponse:\n" + responseJson;
        }
    }

    private static string CreatePrompt(string userInput)
    {
        return $"""
        Sen profesyonel bir moda asistanısın.
        Kullanıcıya kısa, net ve şık kombin önerileri ver.

        Kullanıcı isteği:
        {userInput}

        Cevap formatı:
        1) Kombin Başlığı
        - Üst:
        - Alt:
        - Ayakkabı:
        - Aksesuar:
        - Stil ipucu:

        3 farklı kombin ver.
        """;
    }
}
