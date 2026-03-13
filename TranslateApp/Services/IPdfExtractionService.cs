using TranslateApp.Models;

namespace TranslateApp.Services;

/// <summary>
/// Interface for extracting text content from PDF files.
/// </summary>
public interface IPdfExtractionService
{
    /// <summary>
    /// Extracts text content from a PDF file stream.
    /// </summary>
    /// <param name="pdfStream">The PDF file stream.</param>
    /// <param name="fileName">Original filename for reference.</param>
    /// <returns>Extracted document content with page-level text blocks.</returns>
    DocumentContent ExtractText(Stream pdfStream, string fileName);
}
