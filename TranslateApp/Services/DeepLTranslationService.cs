using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using TranslateApp.Models;

namespace TranslateApp.Services;

/// <summary>
/// Translation service using the DeepL API.
/// Requires a DeepL API key configured in appsettings.json under "DeepL:ApiKey".
/// Free tier: 500,000 characters/month — plenty for development.
/// Sign up at: https://www.deepl.com/pro-api
/// </summary>
public class DeepLTranslationService : ITranslationService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<DeepLTranslationService> _logger;
    private readonly string _apiKey;

    private static readonly List<SupportedLanguage> Languages = new()
    {
        new() { Code = "BG", Name = "Bulgarian" },
        new() { Code = "CS", Name = "Czech" },
        new() { Code = "DA", Name = "Danish" },
        new() { Code = "DE", Name = "German" },
        new() { Code = "EL", Name = "Greek" },
        new() { Code = "EN-US", Name = "English (US)" },
        new() { Code = "EN-GB", Name = "English (UK)" },
        new() { Code = "ES", Name = "Spanish" },
        new() { Code = "ET", Name = "Estonian" },
        new() { Code = "FI", Name = "Finnish" },
        new() { Code = "FR", Name = "French" },
        new() { Code = "HU", Name = "Hungarian" },
        new() { Code = "ID", Name = "Indonesian" },
        new() { Code = "IT", Name = "Italian" },
        new() { Code = "JA", Name = "Japanese" },
        new() { Code = "KO", Name = "Korean" },
        new() { Code = "LT", Name = "Lithuanian" },
        new() { Code = "LV", Name = "Latvian" },
        new() { Code = "NB", Name = "Norwegian" },
        new() { Code = "NL", Name = "Dutch" },
        new() { Code = "PL", Name = "Polish" },
        new() { Code = "PT-BR", Name = "Portuguese (Brazil)" },
        new() { Code = "PT-PT", Name = "Portuguese (Portugal)" },
        new() { Code = "RO", Name = "Romanian" },
        new() { Code = "RU", Name = "Russian" },
        new() { Code = "SK", Name = "Slovak" },
        new() { Code = "SL", Name = "Slovenian" },
        new() { Code = "SV", Name = "Swedish" },
        new() { Code = "TR", Name = "Turkish" },
        new() { Code = "UK", Name = "Ukrainian" },
        new() { Code = "ZH", Name = "Chinese" }
    };

    public DeepLTranslationService(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<DeepLTranslationService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _apiKey = configuration["DeepL:ApiKey"]
            ?? throw new InvalidOperationException(
                "DeepL API key not configured. Set 'DeepL:ApiKey' in appsettings.json or user secrets.");

        // DeepL free API uses api-free.deepl.com, pro uses api.deepl.com
        var baseUrl = configuration["DeepL:BaseUrl"] ?? "https://api-free.deepl.com";
        _httpClient.BaseAddress = new Uri(baseUrl);
        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("DeepL-Auth-Key", _apiKey);
    }

    public async Task<List<string>> TranslateAsync(
        List<string> texts,
        string targetLanguage,
        string? sourceLanguage = null)
    {
        if (texts.Count == 0)
            return new List<string>();

        _logger.LogInformation("Translating {Count} text blocks to {Language}",
            texts.Count, targetLanguage);

        // DeepL supports batch translation — send all texts at once
        var requestBody = new DeepLRequest
        {
            Text = texts,
            TargetLang = targetLanguage.ToUpperInvariant(),
            SourceLang = sourceLanguage?.ToUpperInvariant()
        };

        var json = JsonSerializer.Serialize(requestBody, new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        });

        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("/v2/translate", content);

        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync();
            _logger.LogError("DeepL API error {StatusCode}: {Body}",
                response.StatusCode, errorBody);
            throw new HttpRequestException(
                $"DeepL translation failed with status {response.StatusCode}: {errorBody}");
        }

        var responseJson = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<DeepLResponse>(responseJson, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        });

        return result?.Translations.Select(t => t.Text).ToList()
            ?? throw new InvalidOperationException("Empty response from DeepL API");
    }

    public List<SupportedLanguage> GetSupportedLanguages() => Languages;

    // --- DeepL API DTOs ---

    private class DeepLRequest
    {
        public List<string> Text { get; set; } = new();
        public string TargetLang { get; set; } = string.Empty;
        public string? SourceLang { get; set; }
    }

    private class DeepLResponse
    {
        public List<DeepLTranslation> Translations { get; set; } = new();
    }

    private class DeepLTranslation
    {
        public string DetectedSourceLanguage { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
    }
}
