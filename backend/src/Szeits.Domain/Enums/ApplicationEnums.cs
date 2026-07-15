namespace Szeits.Domain.Enums;

/// <summary>Exact 10-stage pipeline from the Application Management spec, in order.</summary>
public enum ApplicationStatus
{
    Applied,
    UnderReview,
    Shortlisted,
    InterviewScheduled,
    TechnicalRound,
    HRRound,
    Selected,
    OfferReleased,
    Joined,
    Rejected
}
