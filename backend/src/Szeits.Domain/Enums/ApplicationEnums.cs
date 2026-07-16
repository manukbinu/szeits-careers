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
    Rejected,

    /// <summary>Candidate-initiated — distinct from Rejected so hiring-funnel analytics don't
    /// conflate "we didn't want them" with "they didn't want us". Reachable only via
    /// JobApplicationService.WithdrawMyApplicationAsync, never through the general status-update
    /// endpoint. Appended last: enum is stored as a plain int column, so this is additive.</summary>
    Withdrawn
}
