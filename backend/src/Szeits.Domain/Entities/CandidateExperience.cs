using Szeits.Domain.Common;

namespace Szeits.Domain.Entities;

/// <summary>Structured home for the AI-parser's "Previous Companies / Job Titles / Work
/// Experience" extraction targets — not explicitly named as its own table in the spec's table
/// list, but implied by those extraction fields the same way Education/Certifications are.</summary>
public class CandidateExperience : BaseEntity
{
    public long CandidateId { get; set; }
    public Candidate Candidate { get; set; } = null!;

    public string CompanyName { get; set; } = null!;
    public string JobTitle { get; set; } = null!;
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public bool IsCurrent { get; set; }
    public string? Description { get; set; }
    public string? Location { get; set; }
}
