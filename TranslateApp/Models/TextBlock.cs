namespace TranslateApp.Models;

/// <summary>
/// Represents a block of text extracted from a PDF page.
/// </summary>
public class TextBlock
{
    /// <summary>Sequence index of this block on the page.</summary>
    public int Index { get; set; }

    /// <summary>The original extracted text.</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>Bounding box top-left X (points).</summary>
    public double X { get; set; }

    /// <summary>Bounding box top-left Y (points).</summary>
    public double Y { get; set; }

    /// <summary>Bounding box width (points).</summary>
    public double Width { get; set; }

    /// <summary>Bounding box height (points).</summary>
    public double Height { get; set; }

    /// <summary>Approximate font size.</summary>
    public double FontSize { get; set; }
}
