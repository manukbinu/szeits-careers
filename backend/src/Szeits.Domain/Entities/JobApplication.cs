using Szeits.Domain.Common;
using Szeits.Domain.Enums;

namespace Szeits.Domain.Entities;

/// <summary>Maps to the spec's "Applications" table. Named JobApplication (not Application) to
/// avoid reading as ambiguous next to ASP.NET Core's WebApplication/IApplicationBuilder in
/// hosting/composition code.</summary>
public class JobApplication : BaseEntity
{
    public long VacancyId { get; set; }
    public Vacancy Vacancy { get; set; } = null!;

    public long CandidateId { get; set; }
    public Candidate Candidate { get; set; } = null!;

    public ApplicationStatus Status { get; set; } = ApplicationStatus.Applied;
    public DateTime AppliedAt { get; set; }
    public string? CoverLetter { get; set; }
    public CandidateSource Source { get; set; } = CandidateSource.AppliedViaPortal;
    public string? RejectionReason { get; set; }
    public DateTime CurrentStageChangedAt { get; set; }

    public long? ReviewedByUserId { get; set; }
    public User? ReviewedByUser { get; set; }

    public ICollection<ApplicationStatusHistory> StatusHistory { get; set; } = new List<ApplicationStatusHistory>();
    public ICollection<Interview> Interviews { get; set; } = new List<Interview>();
}
