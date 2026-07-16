namespace Szeits.Infrastructure.ResumeParsing;

/// <summary>Shared PDF/DOCX raw-text extraction used by both StubResumeParser and
/// AnthropicResumeParser. Legacy .doc (binary, not OOXML) is not supported.</summary>
public static class ResumeTextExtractor
{
    public static string Extract(string fileName, Stream fileContent) =>
        Path.GetExtension(fileName).ToLowerInvariant() switch
        {
            ".pdf" => PdfTextExtractor.ExtractText(fileContent),
            ".docx" => DocxTextExtractor.ExtractText(fileContent),
            _ => string.Empty,
        };
}
