using PdfSharp.Fonts;

namespace Szeits.Infrastructure.Reporting;

/// <summary>PDFsharp 6.x's core package (used deliberately over the Windows-only GDI build — see
/// PdfExportService's doc comment on cross-platform Linux deployment) does zero OS font
/// enumeration on its own and throws unless GlobalFontSettings.FontResolver is set. This resolver
/// reads a TTF straight off disk: Windows' bundled Arial for local dev, and — on the Linux
/// deployment target — the `fonts-liberation` package's Arial-metric-compatible, permissively
/// licensed equivalent (falling back to DejaVu Sans if that package isn't installed). Deployment
/// provisioning notes must include `apt install fonts-liberation`.</summary>
public class SystemFontResolver : IFontResolver
{
    private const string RegularFace = "ReportFont#Regular";
    private const string BoldFace = "ReportFont#Bold";

    public byte[] GetFont(string faceName) => File.ReadAllBytes(ResolveFontPath(faceName));

    public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic) =>
        new(isBold ? BoldFace : RegularFace);

    private static string ResolveFontPath(string faceName)
    {
        var isBold = faceName == BoldFace;

        var candidates = OperatingSystem.IsWindows()
            ? [Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), isBold ? "arialbd.ttf" : "arial.ttf")]
            : isBold
                ? (string[])
                [
                    "/usr/share/fonts/truetype/liberation/LiberationSans-Bold.ttf",
                    "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf",
                ]
                : (string[])
                [
                    "/usr/share/fonts/truetype/liberation/LiberationSans-Regular.ttf",
                    "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf",
                ];

        return candidates.FirstOrDefault(File.Exists)
            ?? throw new InvalidOperationException(
                "No usable TTF font found for PDF export. On Linux, install the 'fonts-liberation' package.");
    }
}
