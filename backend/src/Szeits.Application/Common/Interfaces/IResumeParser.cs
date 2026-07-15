using Szeits.Application.Common.Models;

namespace Szeits.Application.Common.Interfaces;

/// <summary>Port for resume text extraction + AI-assisted field population. Phase 0/2 wires a
/// stub implementation (StubResumeParser) that extracts real raw text but leaves structured
/// fields mostly empty for manual entry. Swapping to a real engine (most likely the Anthropic
/// API) later is a one-line DI change in Infrastructure/DependencyInjection.cs — no caller
/// changes anywhere in Application or WebApi.</summary>
public interface IResumeParser
{
    Task<ResumeParseResult> ParseAsync(Stream fileContent, string fileName, string contentType, CancellationToken cancellationToken = default);
}
