using TranslateApp.Models;

namespace TranslateApp.Services;

/// <summary>
/// In-memory document store. In production, replace with a database.
/// Stores extracted documents and their translations.
/// </summary>
public class DocumentStore
{
    private readonly Dictionary<Guid, DocumentContent> _documents = new();
    private readonly Dictionary<string, TranslationResult> _translations = new();
    private readonly Dictionary<Guid, byte[]> _pdfFiles = new();

    /// <summary>Store the raw PDF bytes for later retrieval.</summary>
    public void StorePdf(Guid documentId, byte[] pdfBytes)
    {
        _pdfFiles[documentId] = pdfBytes;
    }

    /// <summary>Get the raw PDF bytes.</summary>
    public byte[]? GetPdf(Guid documentId)
    {
        return _pdfFiles.TryGetValue(documentId, out var bytes) ? bytes : null;
    }

    /// <summary>Store an extracted document.</summary>
    public void StoreDocument(DocumentContent document)
    {
        _documents[document.Id] = document;
    }

    /// <summary>Get an extracted document by ID.</summary>
    public DocumentContent? GetDocument(Guid documentId)
    {
        return _documents.TryGetValue(documentId, out var doc) ? doc : null;
    }

    /// <summary>Get all stored documents (metadata only).</summary>
    public List<DocumentContent> GetAllDocuments()
    {
        return _documents.Values.ToList();
    }

    /// <summary>Store a translation result. Key is "docId:lang".</summary>
    public void StoreTranslation(TranslationResult translation)
    {
        var key = $"{translation.DocumentId}:{translation.TargetLanguage}";
        _translations[key] = translation;
    }

    /// <summary>Get a cached translation if available.</summary>
    public TranslationResult? GetTranslation(Guid documentId, string targetLanguage)
    {
        var key = $"{documentId}:{targetLanguage.ToUpperInvariant()}";
        return _translations.TryGetValue(key, out var result) ? result : null;
    }
}
