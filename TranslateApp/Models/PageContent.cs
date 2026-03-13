namespace TranslateApp.Models;

/// <summary>
/// Represents one page of extracted content from a PDF.
/// </summary>
public class PageContent
{
    /// <summary>1-based page number.</summary>
    public int PageNumber { get; set; }

    /// <summary>Page width in points.</summary>
    public double Width { get; set; }

    /// <summary>Page height in points.</summary>
    public double Height { get; set; }

    /// <summary>All text blocks found on this page.</summary>
    public List<TextBlock> Blocks { get; set; } = new();
}
