using Szeits.Domain.Common;

namespace Szeits.Domain.Entities;

public class InterviewPanelist : BaseEntity
{
    public long InterviewId { get; set; }
    public Interview Interview { get; set; } = null!;

    public long EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public bool IsPrimary { get; set; }
}
