using TranslateApp.Models;

namespace TranslateApp.Services;

/// <summary>
/// Interface for translating text between languages.
/// </summary>
public interface ITranslationService
{
    /// <summary>
    /// Translates a list of text strings to the target language.
    /// </summary>
    /// <param name="texts">The texts to translate.</param>
    /// <param name="targetLanguage">Target language code (e.g. "es", "fr").</param>
    /// <param name="sourceLanguage">Source language code, or null for auto-detect.</param>
    /// <returns>Translated texts in the same order.</returns>
    Task<List<string>> TranslateAsync(List<string> texts, string targetLanguage, string? sourceLanguage = null);

    /// <summary>
    /// Returns the list of supported languages.
    /// </summary>
    List<SupportedLanguage> GetSupportedLanguages();
}
