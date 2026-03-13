namespace TranslateApp.Models;

/// <summary>
/// Full translation result for a document.
/// </summary>
public class TranslationResult
{
    /// <summary>Reference to the original document.</summary>
    public Guid DocumentId { get; set; }

    /// <summary>Target language code (e.g. "es", "fr", "de").</summary>
    public string TargetLanguage { get; set; } = string.Empty;

    /// <summary>Detected or assumed source language.</summary>
    public string SourceLanguage { get; set; } = string.Empty;

    /// <summary>Translated pages.</summary>
    public List<TranslatedPage> Pages { get; set; } = new();

    /// <summary>Timestamp of translation.</summary>
    public DateTime TranslatedAt { get; set; } = DateTime.UtcNow;
}
