using Szeits.Domain.Common;
using Szeits.Domain.Enums;

namespace Szeits.Domain.Entities;

/// <summary>Structured home for the AI-parser's "Languages Known" extraction target —
/// structured like Education/Certifications rather than flattened into a string.</summary>
public class CandidateLanguage : BaseEntity
{
    public long CandidateId { get; set; }
    public Candidate Candidate { get; set; } = null!;

    public string LanguageName { get; set; } = null!;
    public ProficiencyLevel? ProficiencyLevel { get; set; }
}
