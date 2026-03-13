namespace TranslateApp.Models;

/// <summary>
/// A translated page containing all translated blocks.
/// </summary>
public class TranslatedPage
{
    public int PageNumber { get; set; }

    public List<TranslatedBlock> Blocks { get; set; } = new();
}
