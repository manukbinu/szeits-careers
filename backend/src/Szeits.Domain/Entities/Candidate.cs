using Szeits.Domain.Common;
using Szeits.Domain.Enums;

namespace Szeits.Domain.Entities;

public class Candidate : BaseEntity
{
    public long UserId { get; set; }
    public User User { get; set; } = null!;

    public long? CountryId { get; set; }
    public Country? Country { get; set; }

    public long? NationalityCountryId { get; set; }
    public Country? NationalityCountry { get; set; }

    public string? PhoneCountryCode { get; set; }
    public string? StateProvince { get; set; }
    public string? City { get; set; }
    public string? Address { get; set; }

    public long? TimeZoneId { get; set; }
    public TimeZoneOption? TimeZone { get; set; }

    public WorkAuthorizationStatus? WorkAuthorizationStatus { get; set; }
    public string? WorkAuthorizationDetails { get; set; }

    public string? CurrentJobTitle { get; set; }
    public string? CurrentCompany { get; set; }
    public decimal? YearsOfExperience { get; set; }

    public string? PreferredLocation { get; set; }
    public WorkMode? EmploymentPreference { get; set; }

    public string? LinkedInUrl { get; set; }
    public string? PortfolioUrl { get; set; }

    public decimal? CurrentSalary { get; set; }
    public decimal? ExpectedSalary { get; set; }
    public string? SalaryCurrency { get; set; }
    public int? NoticePeriodDays { get; set; }

    public string? ResumeFileUrl { get; set; }
    public string? ResumeFileName { get; set; }
    public DateTime? ResumeUploadedAt { get; set; }
    public string? ResumeRawText { get; set; }
    public ResumeParseStatus ResumeParseStatus { get; set; } = ResumeParseStatus.NotUploaded;
    public DateTime? ResumeParsedAt { get; set; }

    public string? Summary { get; set; }

    /// <summary>Account-level standing — distinct from any single JobApplication's ApplicationStatus.</summary>
    public CandidateStanding Standing { get; set; } = CandidateStanding.Active;
    public CandidateSource Source { get; set; } = CandidateSource.AppliedViaPortal;

    public Employee? Employee { get; set; }
    public ICollection<CandidateSkill> CandidateSkills { get; set; } = new List<CandidateSkill>();
    public ICollection<Education> Education { get; set; } = new List<Education>();
    public ICollection<CandidateExperience> Experience { get; set; } = new List<CandidateExperience>();
    public ICollection<Certification> Certifications { get; set; } = new List<Certification>();
    public ICollection<CandidateLanguage> Languages { get; set; } = new List<CandidateLanguage>();
    public ICollection<CandidateProject> Projects { get; set; } = new List<CandidateProject>();
    public ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();
}
