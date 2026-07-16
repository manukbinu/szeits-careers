using Szeits.Domain.Enums;

namespace Szeits.Domain.Constants;

/// <summary>Legal next-states for each ApplicationStatus, same Dictionary shape as
/// RolePermissionMatrix. Enforced by JobApplicationService.UpdateStatusAsync — an attempted
/// transition not listed here throws ConflictException. Withdrawn is reachable only via
/// JobApplicationService.WithdrawMyApplicationAsync (from any non-terminal status), not through
/// this map or the general status-update endpoint.</summary>
public static class ApplicationStatusTransitions
{
    public static readonly IReadOnlyDictionary<ApplicationStatus, ApplicationStatus[]> Legal = new Dictionary<ApplicationStatus, ApplicationStatus[]>
    {
        [ApplicationStatus.Applied] = [ApplicationStatus.UnderReview, ApplicationStatus.Rejected],
        [ApplicationStatus.UnderReview] = [ApplicationStatus.Shortlisted, ApplicationStatus.Rejected],
        [ApplicationStatus.Shortlisted] = [ApplicationStatus.InterviewScheduled, ApplicationStatus.Rejected],
        [ApplicationStatus.InterviewScheduled] = [ApplicationStatus.TechnicalRound, ApplicationStatus.HRRound, ApplicationStatus.Rejected],
        [ApplicationStatus.TechnicalRound] = [ApplicationStatus.HRRound, ApplicationStatus.Selected, ApplicationStatus.Rejected],
        [ApplicationStatus.HRRound] = [ApplicationStatus.Selected, ApplicationStatus.Rejected],
        [ApplicationStatus.Selected] = [ApplicationStatus.OfferReleased, ApplicationStatus.Rejected],
        [ApplicationStatus.OfferReleased] = [ApplicationStatus.Joined, ApplicationStatus.Rejected],
        [ApplicationStatus.Joined] = [],
        [ApplicationStatus.Rejected] = [],
        [ApplicationStatus.Withdrawn] = [],
    };

    /// <summary>Non-terminal statuses a candidate may withdraw from.</summary>
    public static readonly ApplicationStatus[] WithdrawableFrom =
    [
        ApplicationStatus.Applied,
        ApplicationStatus.UnderReview,
        ApplicationStatus.Shortlisted,
        ApplicationStatus.InterviewScheduled,
        ApplicationStatus.TechnicalRound,
        ApplicationStatus.HRRound,
        ApplicationStatus.Selected,
        ApplicationStatus.OfferReleased,
    ];
}
