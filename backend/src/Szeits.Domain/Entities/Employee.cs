using Szeits.Domain.Common;
using Szeits.Domain.Enums;

namespace Szeits.Domain.Entities;

public class Employee : BaseEntity
{
    public long UserId { get; set; }
    public User User { get; set; } = null!;

    /// <summary>Required (not nullable) — every Employee has a backing Candidate row holding
    /// the durable "person profile" (skills, education, resume, etc). Staff added directly by
    /// HR without an application get a minimal synthetic Candidate row tagged
    /// Source = AddedByHR so recruitment-funnel analytics can exclude them. See plan Risk #6.</summary>
    public long CandidateId { get; set; }
    public Candidate Candidate { get; set; } = null!;

    public string EmployeeCode { get; set; } = null!;

    public long DepartmentId { get; set; }
    public Department Department { get; set; } = null!;

    public string JobTitle { get; set; } = null!;

    public long? ManagerId { get; set; }
    public Employee? Manager { get; set; }

    public EmploymentType EmploymentType { get; set; }

    /// <summary>Current actual work arrangement — may differ from the candidate-time EmploymentPreference.</summary>
    public WorkMode WorkMode { get; set; }

    public DateOnly HireDate { get; set; }
    public DateOnly? TerminationDate { get; set; }
    public EmploymentStatus EmploymentStatus { get; set; } = EmploymentStatus.Active;

    public long? CountryId { get; set; }
    public Country? Country { get; set; }

    public long? TimeZoneId { get; set; }
    public TimeZoneOption? TimeZone { get; set; }

    public string? WorkEmail { get; set; }
    public decimal? BaseSalary { get; set; }
    public string? SalaryCurrency { get; set; }

    public ICollection<Employee> DirectReports { get; set; } = new List<Employee>();
    public ICollection<TaskItem> AssignedTasks { get; set; } = new List<TaskItem>();
    public ICollection<Deliverable> Deliverables { get; set; } = new List<Deliverable>();
}
