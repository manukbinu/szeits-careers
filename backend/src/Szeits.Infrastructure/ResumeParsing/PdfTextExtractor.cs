using System.Text;
using PdfSharp.Pdf.Content;
using PdfSharp.Pdf.Content.Objects;
using PdfSharp.Pdf.IO;

namespace Szeits.Infrastructure.ResumeParsing;

/// <summary>Best-effort PDF text extraction via PDFsharp's low-level content-stream reader
/// (walks Tj/TJ text-showing operators). PDFsharp is primarily a PDF generation/manipulation
/// library rather than a purpose-built extractor, so this is deliberately defensive — a
/// malformed or complex (e.g. heavily-vector, scanned/image-only) PDF degrades to an empty
/// string rather than throwing. Good enough for the Phase 0/2 stub parser; evaluate a
/// purpose-built extractor (Docnet.Core, or shelling out to `pdftotext`) for Phase 2's real
/// engine — see plan Risk re: the UglyToad.PdfPig package being unsafe to use.</summary>
public static class PdfTextExtractor
{
    public static string ExtractText(Stream pdfStream)
    {
        try
        {
            using var document = PdfReader.Open(pdfStream, PdfDocumentOpenMode.Import);
            var builder = new StringBuilder();

            foreach (var page in document.Pages.Cast<PdfSharp.Pdf.PdfPage>())
            {
                var content = ContentReader.ReadContent(page);
                ExtractTextFromSequence(content, builder);
                builder.AppendLine();
            }

            return builder.ToString().Trim();
        }
        catch
        {
            return string.Empty;
        }
    }

    private static void ExtractTextFromSequence(CSequence sequence, StringBuilder builder)
    {
        foreach (var element in sequence)
        {
            switch (element)
            {
                case COperator { OpCode.Name: "Tj" or "'" } op when op.Operands.Count > 0:
                    AppendOperand(op.Operands[0], builder);
                    break;

                case COperator { OpCode.Name: "TJ" } op when op.Operands.Count > 0:
                    if (op.Operands[0] is CArray array)
                    {
                        foreach (var item in array)
                            if (item is CString str) builder.Append(str.Value);
                    }
                    break;

                case CSequence nested:
                    ExtractTextFromSequence(nested, builder);
                    break;
            }
        }
    }

    private static void AppendOperand(CObject operand, StringBuilder builder)
    {
        if (operand is CString str) builder.Append(str.Value).Append(' ');
    }
}
