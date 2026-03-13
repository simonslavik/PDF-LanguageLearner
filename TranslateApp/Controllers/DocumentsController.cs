using Microsoft.AspNetCore.Mvc;
using TranslateApp.Models;
using TranslateApp.Services;

namespace TranslateApp.Controllers;

/// <summary>
/// API controller for uploading and managing PDF documents.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase
{
    private readonly IPdfExtractionService _pdfService;
    private readonly DocumentStore _store;
    private readonly ILogger<DocumentsController> _logger;

    private const long MaxFileSize = 50 * 1024 * 1024; // 50 MB

    public DocumentsController(
        IPdfExtractionService pdfService,
        DocumentStore store,
        ILogger<DocumentsController> logger)
    {
        _pdfService = pdfService;
        _store = store;
        _logger = logger;
    }

    /// <summary>
    /// Upload a PDF file and extract its text content.
    /// </summary>
    /// <param name="file">The PDF file to upload.</param>
    /// <returns>Extracted document content with text blocks per page.</returns>
    [HttpPost("upload")]
    [RequestSizeLimit(MaxFileSize)]
    public async Task<ActionResult<DocumentContent>> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { error = "No file uploaded." });

        if (!file.ContentType.Equals("application/pdf", StringComparison.OrdinalIgnoreCase)
            && !file.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new { error = "Only PDF files are supported." });
        }

        if (file.Length > MaxFileSize)
            return BadRequest(new { error = $"File too large. Maximum size is {MaxFileSize / (1024 * 1024)} MB." });

        _logger.LogInformation("Received PDF upload: {FileName} ({Size} bytes)",
            file.FileName, file.Length);

        // Read file into memory
        using var memoryStream = new MemoryStream();
        await file.CopyToAsync(memoryStream);
        var pdfBytes = memoryStream.ToArray();

        // Extract text
        memoryStream.Position = 0;
        var document = _pdfService.ExtractText(memoryStream, file.FileName);

        // Store both the raw PDF and the extracted content
        _store.StorePdf(document.Id, pdfBytes);
        _store.StoreDocument(document);

        _logger.LogInformation("Document {Id} extracted: {Pages} pages, {Blocks} total blocks",
            document.Id, document.TotalPages,
            document.Pages.Sum(p => p.Blocks.Count));

        return Ok(document);
    }

    /// <summary>
    /// Get a previously uploaded document by ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    public ActionResult<DocumentContent> GetDocument(Guid id)
    {
        var doc = _store.GetDocument(id);
        if (doc == null)
            return NotFound(new { error = "Document not found." });

        return Ok(doc);
    }

    /// <summary>
    /// Download the original PDF file.
    /// </summary>
    [HttpGet("{id:guid}/pdf")]
    public ActionResult GetPdf(Guid id)
    {
        var doc = _store.GetDocument(id);
        if (doc == null)
            return NotFound(new { error = "Document not found." });

        var pdfBytes = _store.GetPdf(id);
        if (pdfBytes == null)
            return NotFound(new { error = "PDF file not found." });

        return File(pdfBytes, "application/pdf", doc.FileName);
    }

    /// <summary>
    /// List all uploaded documents (metadata).
    /// </summary>
    [HttpGet]
    public ActionResult<List<object>> ListDocuments()
    {
        var docs = _store.GetAllDocuments()
            .Select(d => new
            {
                d.Id,
                d.FileName,
                d.TotalPages,
                d.CreatedAt,
                TotalBlocks = d.Pages.Sum(p => p.Blocks.Count)
            })
            .OrderByDescending(d => d.CreatedAt)
            .ToList();

        return Ok(docs);
    }
}
