using Szeits.Domain.Common;
using Szeits.Domain.Enums;

namespace Szeits.Domain.Entities;

public class Interview : BaseEntity
{
    public long JobApplicationId { get; set; }
    public JobApplication JobApplication { get; set; } = null!;

    public int Round { get; set; }
    public RoundCategory RoundCategory { get; set; }
    public InterviewMode Mode { get; set; }

    public DateTime ScheduledAtUtc { get; set; }

    public long? CandidateTimeZoneId { get; set; }
    public TimeZoneOption? CandidateTimeZone { get; set; }

    public int DurationMinutes { get; set; } = 30;
    public string? LocationOrMeetingLink { get; set; }

    public long PrimaryInterviewerEmployeeId { get; set; }
    public Employee PrimaryInterviewerEmployee { get; set; } = null!;

    public InterviewStatus Status { get; set; } = InterviewStatus.Scheduled;
    public string? Feedback { get; set; }
    public int? Rating { get; set; }
    public InterviewOutcome? Outcome { get; set; }

    public ICollection<InterviewPanelist> Panelists { get; set; } = new List<InterviewPanelist>();
}
