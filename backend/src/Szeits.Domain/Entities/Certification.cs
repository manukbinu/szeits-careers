using Szeits.Domain.Common;

namespace Szeits.Domain.Entities;

public class Certification : BaseEntity
{
    public long CandidateId { get; set; }
    public Candidate Candidate { get; set; } = null!;

    public string Name { get; set; } = null!;
    public string IssuingOrganization { get; set; } = null!;
    public DateOnly IssueDate { get; set; }
    public DateOnly? ExpiryDate { get; set; }
    public string? CredentialId { get; set; }
    public string? CredentialUrl { get; set; }
    public string? DocumentFileUrl { get; set; }
}
