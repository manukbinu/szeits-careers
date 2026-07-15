namespace Szeits.Domain.Enums;

/// <summary>Exact 7-type list from the Notification System spec.</summary>
public enum NotificationType
{
    NewApplication,
    CandidateApproval,
    CandidateRejection,
    Interview,
    NewTaskAssignment,
    DeadlineReminder,
    TaskCompletion
}

public enum NotificationChannel
{
    InApp,
    Email
}
