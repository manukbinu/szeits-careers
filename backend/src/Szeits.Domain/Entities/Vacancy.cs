using Szeits.Domain.Common;
using Szeits.Domain.Enums;

namespace Szeits.Domain.Entities;

public class Vacancy : BaseEntity
{
    public string Title { get; set; } = null!;

    /// <summary>Unique, public-facing URL slug — public vacancy URLs never expose the raw Id.</summary>
    public string Slug { get; set; } = null!;

    public long DepartmentId { get; set; }
    public Department Department { get; set; } = null!;

    public string Description { get; set; } = null!;
    public string? Responsibilities { get; set; }
    public string? Requirements { get; set; }

    public EmploymentType EmploymentType { get; set; }
    public WorkMode WorkMode { get; set; }

    public decimal? MinExperienceYears { get; set; }
    public decimal? MaxExperienceYears { get; set; }

    public string? Location { get; set; }
    public long? CountryId { get; set; }
    public Country? Country { get; set; }

    public decimal? MinSalary { get; set; }
    public decimal? MaxSalary { get; set; }
    public string? SalaryCurrency { get; set; }

    public int OpeningsCount { get; set; } = 1;
    public VacancyStatus Status { get; set; } = VacancyStatus.Draft;
    public DateTime? PostedAt { get; set; }
    public DateOnly? ClosingDate { get; set; }

    public long? HiringManagerEmployeeId { get; set; }
    public Employee? HiringManagerEmployee { get; set; }

    public ICollection<VacancyRequiredSkill> RequiredSkills { get; set; } = new List<VacancyRequiredSkill>();
    public ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();
}
