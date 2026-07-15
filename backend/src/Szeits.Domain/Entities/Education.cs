using Szeits.Domain.Common;

namespace Szeits.Domain.Entities;

public class Education : BaseEntity
{
    public long CandidateId { get; set; }
    public Candidate Candidate { get; set; } = null!;

    public string InstitutionName { get; set; } = null!;
    public string Degree { get; set; } = null!;
    public string FieldOfStudy { get; set; } = null!;
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public string? GradeOrGpa { get; set; }
}
