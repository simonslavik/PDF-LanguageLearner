using Microsoft.AspNetCore.Mvc;
using TranslateApp.Models;
using TranslateApp.Services;

namespace TranslateApp.Controllers;

/// <summary>
/// API controller for translating document content.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TranslationController : ControllerBase
{
    private readonly ITranslationService _translationService;
    private readonly DocumentStore _store;
    private readonly ILogger<TranslationController> _logger;

    public TranslationController(
        ITranslationService translationService,
        DocumentStore store,
        ILogger<TranslationController> logger)
    {
        _translationService = translationService;
        _store = store;
        _logger = logger;
    }

    /// <summary>
    /// Translate a previously uploaded document to the target language.
    /// </summary>
    /// <param name="documentId">The document ID from the upload response.</param>
    /// <param name="targetLanguage">Target language code (e.g. "ES", "FR", "DE").</param>
    [HttpPost("{documentId:guid}")]
    public async Task<ActionResult<TranslationResult>> Translate(
        Guid documentId,
        [FromQuery] string targetLanguage)
    {
        if (string.IsNullOrWhiteSpace(targetLanguage))
            return BadRequest(new { error = "Target language is required (e.g. ?targetLanguage=ES)." });

        var document = _store.GetDocument(documentId);
        if (document == null)
            return NotFound(new { error = "Document not found. Upload a PDF first." });

        // Check cache
        var cached = _store.GetTranslation(documentId, targetLanguage);
        if (cached != null)
        {
            _logger.LogInformation("Returning cached translation for {DocumentId} -> {Language}",
                documentId, targetLanguage);
            return Ok(cached);
        }

        _logger.LogInformation("Translating document {DocumentId} to {Language}",
            documentId, targetLanguage);

        var result = new TranslationResult
        {
            DocumentId = documentId,
            TargetLanguage = targetLanguage.ToUpperInvariant()
        };

        // Translate page by page
        foreach (var page in document.Pages)
        {
            var texts = page.Blocks.Select(b => b.Text).ToList();

            if (texts.Count == 0)
            {
                result.Pages.Add(new TranslatedPage { PageNumber = page.PageNumber });
                continue;
            }

            var translated = await _translationService.TranslateAsync(texts, targetLanguage);

            var translatedPage = new TranslatedPage
            {
                PageNumber = page.PageNumber,
                Blocks = page.Blocks.Select((block, i) => new TranslatedBlock
                {
                    Index = block.Index,
                    OriginalText = block.Text,
                    TranslatedText = i < translated.Count ? translated[i] : block.Text
                }).ToList()
            };

            result.Pages.Add(translatedPage);
        }

        // Cache the result
        _store.StoreTranslation(result);

        _logger.LogInformation("Translation complete for {DocumentId} -> {Language}: {Blocks} blocks",
            documentId, targetLanguage,
            result.Pages.Sum(p => p.Blocks.Count));

        return Ok(result);
    }

    /// <summary>
    /// Get supported target languages.
    /// </summary>
    [HttpGet("languages")]
    public ActionResult<List<SupportedLanguage>> GetLanguages()
    {
        return Ok(_translationService.GetSupportedLanguages());
    }
}
