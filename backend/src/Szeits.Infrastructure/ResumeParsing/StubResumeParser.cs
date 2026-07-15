using System.Text.RegularExpressions;
using Szeits.Application.Common.Interfaces;
using Szeits.Application.Common.Models;

namespace Szeits.Infrastructure.ResumeParsing;

/// <summary>Phase 0/2 stub: extracts real raw text from PDF/DOCX and does best-effort regex
/// extraction for email/phone/LinkedIn, but deliberately leaves skills/education/experience/
/// languages/projects empty for the candidate to fill in manually. Wired via DI behind
/// IResumeParser — swapping to a real AI-based engine later (most likely the Anthropic API) is
/// a one-line change in Infrastructure/DependencyInjection.cs, no caller changes anywhere.
/// Legacy .doc (binary, not OOXML) is not supported yet — see plan Risk.</summary>
public partial class StubResumeParser : IResumeParser
{
    public Task<ResumeParseResult> ParseAsync(Stream fileContent, string fileName, string contentType, CancellationToken cancellationToken = default)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        var rawText = extension switch
        {
            ".pdf" => PdfTextExtractor.ExtractText(fileContent),
            ".docx" => DocxTextExtractor.ExtractText(fileContent),
            _ => string.Empty, // .doc (legacy binary) unsupported for now
        };

        var result = new ResumeParseResult
        {
            RawText = rawText,
            Email = EmailPattern().Match(rawText) is { Success: true } emailMatch ? emailMatch.Value : null,
            MobileNumber = PhonePattern().Match(rawText) is { Success: true } phoneMatch ? phoneMatch.Value.Trim() : null,
            LinkedInUrl = LinkedInPattern().Match(rawText) is { Success: true } linkedInMatch ? linkedInMatch.Value : null,
        };

        return Task.FromResult(result);
    }

    [GeneratedRegex(@"[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}")]
    private static partial Regex EmailPattern();

    [GeneratedRegex(@"(\+?\d{1,3}[\s.-]?)?\(?\d{2,4}\)?[\s.-]?\d{3,4}[\s.-]?\d{3,4}")]
    private static partial Regex PhonePattern();

    [GeneratedRegex(@"(https?://)?([\w]+\.)?linkedin\.com/in/[a-zA-Z0-9\-_%]+/?")]
    private static partial Regex LinkedInPattern();
}
