using TranslateApp.Models;

namespace TranslateApp.Services;

/// <summary>
/// A mock translation service for development/testing.
/// Returns the original text prefixed with the target language code.
/// Use this when you don't have a DeepL API key yet.
/// </summary>
public class MockTranslationService : ITranslationService
{
    private readonly ILogger<MockTranslationService> _logger;

    public MockTranslationService(ILogger<MockTranslationService> logger)
    {
        _logger = logger;
    }

    public Task<List<string>> TranslateAsync(
        List<string> texts,
        string targetLanguage,
        string? sourceLanguage = null)
    {
        _logger.LogInformation(
            "[MOCK] Translating {Count} blocks to {Language} (returning prefixed originals)",
            texts.Count, targetLanguage);

        var results = texts
            .Select(t => $"[{targetLanguage.ToUpper()}] {t}")
            .ToList();

        return Task.FromResult(results);
    }

    public List<SupportedLanguage> GetSupportedLanguages() => new()
    {
        new() { Code = "EN", Name = "English" },
        new() { Code = "ES", Name = "Spanish" },
        new() { Code = "FR", Name = "French" },
        new() { Code = "DE", Name = "German" },
        new() { Code = "CS", Name = "Czech" },
        new() { Code = "IT", Name = "Italian" },
        new() { Code = "PT", Name = "Portuguese" },
        new() { Code = "RU", Name = "Russian" },
        new() { Code = "JA", Name = "Japanese" },
        new() { Code = "ZH", Name = "Chinese" },
        new() { Code = "KO", Name = "Korean" }
    };
}
