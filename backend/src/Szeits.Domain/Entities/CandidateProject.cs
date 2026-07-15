using Szeits.Domain.Common;

namespace Szeits.Domain.Entities;

/// <summary>Structured home for the AI-parser's "Projects" extraction target — the candidate's
/// personal/professional project history from their resume. Distinct from the internal EMS
/// Project entity, which is company-internal work that Tasks reference.</summary>
public class CandidateProject : BaseEntity
{
    public long CandidateId { get; set; }
    public Candidate Candidate { get; set; } = null!;

    public string ProjectName { get; set; } = null!;
    public string? Description { get; set; }
    public string? TechnologiesUsed { get; set; }
    public string? ProjectUrl { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
}
