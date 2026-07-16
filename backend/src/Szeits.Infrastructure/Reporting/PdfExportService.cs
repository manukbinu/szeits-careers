using PdfSharp.Drawing;
using PdfSharp.Pdf;
using Szeits.Application.Common.Interfaces;

namespace Szeits.Infrastructure.Reporting;

/// <summary>Simple tabular PDF export drawn directly with PDFsharp's core XGraphics API
/// (PDFsharp 6.x, MIT license, no revenue threshold — see plan Risk re: avoiding QuestPDF's
/// commercial license). Deliberately plain (no MigraDoc dependency) to keep the Phase 0
/// footprint small; revisit for richer report layout when Phase 4 wires this up for real.</summary>
public class PdfExportService : IPdfExportService
{
    private const double PageMargin = 40;
    private const double RowHeight = 20;

    public Task<byte[]> ExportAsync<T>(
        string title,
        IReadOnlyList<string> columnHeaders,
        IReadOnlyList<T> rows,
        Func<T, IReadOnlyList<string>> rowSelector,
        CancellationToken cancellationToken = default)
    {
        using var document = new PdfDocument();
        var page = document.AddPage();
        var gfx = XGraphics.FromPdfPage(page);
        double pageWidth = page.Width.Point;
        double pageHeight = page.Height.Point;

        var titleFont = new XFont("ReportFont", 16, XFontStyleEx.Bold);
        var headerFont = new XFont("ReportFont", 10, XFontStyleEx.Bold);
        var bodyFont = new XFont("ReportFont", 9, XFontStyleEx.Regular);

        double y = PageMargin;
        gfx.DrawString(title, titleFont, XBrushes.Black, new XPoint(PageMargin, y));
        y += 30;

        var columnWidth = (pageWidth - 2 * PageMargin) / Math.Max(columnHeaders.Count, 1);

        void DrawRow(IReadOnlyList<string> cells, XFont font)
        {
            for (var col = 0; col < cells.Count; col++)
            {
                var x = PageMargin + col * columnWidth;
                gfx.DrawString(cells[col], font, XBrushes.Black, new XRect(x, y, columnWidth - 4, RowHeight), XStringFormats.TopLeft);
            }
            y += RowHeight;
        }

        DrawRow(columnHeaders, headerFont);
        gfx.DrawLine(XPens.Gray, PageMargin, y, pageWidth - PageMargin, y);
        y += 4;

        foreach (var row in rows)
        {
            if (y > pageHeight - PageMargin)
            {
                page = document.AddPage();
                gfx = XGraphics.FromPdfPage(page);
                pageWidth = page.Width.Point;
                pageHeight = page.Height.Point;
                y = PageMargin;
            }

            DrawRow(rowSelector(row), bodyFont);
        }

        using var stream = new MemoryStream();
        document.Save(stream);
        return Task.FromResult(stream.ToArray());
    }
}
