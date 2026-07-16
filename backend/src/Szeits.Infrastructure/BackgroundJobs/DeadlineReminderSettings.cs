namespace Szeits.Infrastructure.BackgroundJobs;

public class DeadlineReminderSettings
{
    public const string SectionName = "DeadlineReminder";

    public int IntervalMinutes { get; set; } = 60;
}
