namespace TranslateApp.Models;

/// <summary>
/// Full extraction result for an uploaded PDF document.
/// </summary>
public class DocumentContent
{
    /// <summary>Unique identifier for this document.</summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Original filename.</summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>Total page count.</summary>
    public int TotalPages { get; set; }

    /// <summary>Extracted pages with text blocks.</summary>
    public List<PageContent> Pages { get; set; } = new();

    /// <summary>Timestamp of extraction.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
