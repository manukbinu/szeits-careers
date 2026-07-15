using Szeits.Domain.Common;
using Szeits.Domain.Enums;

namespace Szeits.Domain.Entities;

/// <summary>Internal EMS project — Tasks reference this, not CandidateProject (which is a
/// candidate's personal/professional project history from their resume).</summary>
public class Project : BaseEntity
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }

    public long? DepartmentId { get; set; }
    public Department? Department { get; set; }

    public long? OwnerEmployeeId { get; set; }
    public Employee? OwnerEmployee { get; set; }

    public ProjectStatus Status { get; set; } = ProjectStatus.Planning;
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }

    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
