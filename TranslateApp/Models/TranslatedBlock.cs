namespace TranslateApp.Models;

/// <summary>
/// A translated text block, paired with its original block index.
/// </summary>
public class TranslatedBlock
{
    /// <summary>Index matching the original TextBlock.Index.</summary>
    public int Index { get; set; }

    /// <summary>The original text.</summary>
    public string OriginalText { get; set; } = string.Empty;

    /// <summary>The translated text.</summary>
    public string TranslatedText { get; set; } = string.Empty;
}
