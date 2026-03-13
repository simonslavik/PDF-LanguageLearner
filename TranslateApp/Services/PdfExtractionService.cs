using TranslateApp.Models;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

namespace TranslateApp.Services;

/// <summary>
/// Extracts text from PDF files using PdfPig.
/// Groups words into lines and paragraphs based on spatial proximity.
/// </summary>
public class PdfExtractionService : IPdfExtractionService
{
    private readonly ILogger<PdfExtractionService> _logger;

    public PdfExtractionService(ILogger<PdfExtractionService> logger)
    {
        _logger = logger;
    }

    public DocumentContent ExtractText(Stream pdfStream, string fileName)
    {
        var document = new DocumentContent
        {
            FileName = fileName
        };

        using var pdf = PdfDocument.Open(pdfStream);
        document.TotalPages = pdf.NumberOfPages;

        _logger.LogInformation("Extracting text from '{FileName}' ({Pages} pages)",
            fileName, pdf.NumberOfPages);

        for (var i = 1; i <= pdf.NumberOfPages; i++)
        {
            var pdfPage = pdf.GetPage(i);
            var pageContent = ExtractPageContent(pdfPage, i);
            document.Pages.Add(pageContent);
        }

        return document;
    }

    private PageContent ExtractPageContent(Page pdfPage, int pageNumber)
    {
        var pageContent = new PageContent
        {
            PageNumber = pageNumber,
            Width = pdfPage.Width,
            Height = pdfPage.Height
        };

        // Get words from the page
        var words = pdfPage.GetWords().ToList();

        if (words.Count == 0)
        {
            _logger.LogWarning("Page {PageNumber}: No text found (may be scanned/image-based)", pageNumber);
            return pageContent;
        }

        // Group words into text blocks (paragraphs) by spatial proximity
        var blocks = GroupWordsIntoBlocks(words);

        var blockIndex = 0;
        foreach (var block in blocks)
        {
            if (!string.IsNullOrWhiteSpace(block.Text))
            {
                block.Index = blockIndex++;
                pageContent.Blocks.Add(block);
            }
        }

        _logger.LogDebug("Page {PageNumber}: Extracted {BlockCount} text blocks",
            pageNumber, pageContent.Blocks.Count);

        return pageContent;
    }

    /// <summary>
    /// Groups words into lines (by similar Y position), then merges lines
    /// into paragraph blocks (by vertical proximity).
    /// </summary>
    private List<Models.TextBlock> GroupWordsIntoBlocks(List<Word> words)
    {
        if (words.Count == 0)
            return new List<Models.TextBlock>();

        // Sort words by Y (top to bottom) then X (left to right)
        // PDF coordinates have Y increasing upward, so we sort descending Y
        var sorted = words
            .OrderByDescending(w => w.BoundingBox.Bottom)
            .ThenBy(w => w.BoundingBox.Left)
            .ToList();

        // Step 1: group words into lines (words with similar Y coordinates)
        var lines = new List<LineGroup>();
        LineGroup? currentLine = null;

        foreach (var word in sorted)
        {
            var wordY = word.BoundingBox.Bottom;
            var wordHeight = word.BoundingBox.Height;
            var tolerance = Math.Max(wordHeight * 0.5, 2);

            if (currentLine == null || Math.Abs(wordY - currentLine.Y) > tolerance)
            {
                currentLine = new LineGroup { Y = wordY };
                lines.Add(currentLine);
            }

            currentLine.Words.Add(word);
        }

        // Step 2: merge lines into paragraph blocks (lines close together vertically)
        var blocks = new List<Models.TextBlock>();
        var currentBlock = new BlockBuilder();

        for (int i = 0; i < lines.Count; i++)
        {
            if (currentBlock.Lines.Count == 0)
            {
                currentBlock.Lines.Add(lines[i]);
                continue;
            }

            var prevLine = currentBlock.Lines[^1];
            var gap = prevLine.Y - lines[i].Y; // distance between lines
            var avgHeight = (prevLine.AverageHeight + lines[i].AverageHeight) / 2;

            // If the gap is more than 1.8x the average line height, start a new block
            if (gap > avgHeight * 1.8)
            {
                blocks.Add(currentBlock.Build());
                currentBlock = new BlockBuilder();
            }

            currentBlock.Lines.Add(lines[i]);
        }

        if (currentBlock.Lines.Count > 0)
        {
            blocks.Add(currentBlock.Build());
        }

        return blocks;
    }

    private class LineGroup
    {
        public double Y { get; set; }
        public List<Word> Words { get; set; } = new();
        public double AverageHeight => Words.Count > 0
            ? Words.Average(w => w.BoundingBox.Height)
            : 12;
    }

    private class BlockBuilder
    {
        public List<LineGroup> Lines { get; set; } = new();

        public Models.TextBlock Build()
        {
            var allWords = Lines.SelectMany(l =>
                l.Words.OrderBy(w => w.BoundingBox.Left)).ToList();

            var text = string.Join("\n", Lines.Select(l =>
                string.Join(" ", l.Words
                    .OrderBy(w => w.BoundingBox.Left)
                    .Select(w => w.Text))));

            var minX = allWords.Min(w => w.BoundingBox.Left);
            var maxX = allWords.Max(w => w.BoundingBox.Right);
            var minY = allWords.Min(w => w.BoundingBox.Bottom);
            var maxY = allWords.Max(w => w.BoundingBox.Top);

            var avgFontSize = allWords.Average(w => w.Letters.Count > 0
                ? w.Letters.Average(l => l.FontSize)
                : 12);

            return new Models.TextBlock
            {
                Text = text.Trim(),
                X = minX,
                Y = minY,
                Width = maxX - minX,
                Height = maxY - minY,
                FontSize = Math.Round(avgFontSize, 1)
            };
        }
    }
}
