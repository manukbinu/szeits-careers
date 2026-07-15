namespace Szeits.Domain.Enums;

/// <summary>Aligns with the TechnicalRound/HRRound stages of ApplicationStatus.</summary>
public enum RoundCategory
{
    Screening,
    Technical,
    HR,
    Final,
    Other
}

public enum InterviewMode
{
    Phone,
    Video,
    InPerson
}

public enum InterviewStatus
{
    Scheduled,
    Completed,
    Cancelled,
    Rescheduled,
    NoShow
}

public enum InterviewOutcome
{
    Pending,
    Passed,
    Failed
}
