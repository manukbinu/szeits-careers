using DocumentFormat.OpenXml.Packaging;

namespace Szeits.Infrastructure.ResumeParsing;

/// <summary>.docx (OOXML) text extraction via the official OpenXml SDK. Does not handle legacy
/// binary .doc (Word 97-2003) — see plan Risk re: needing a LibreOffice headless conversion
/// step for that format in Phase 2.</summary>
public static class DocxTextExtractor
{
    public static string ExtractText(Stream docxStream)
    {
        try
        {
            using var document = WordprocessingDocument.Open(docxStream, false);
            return document.MainDocumentPart?.Document?.Body?.InnerText ?? string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }
}
