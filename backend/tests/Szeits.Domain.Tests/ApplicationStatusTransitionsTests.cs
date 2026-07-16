using FluentAssertions;
using Szeits.Domain.Constants;
using Szeits.Domain.Enums;

namespace Szeits.Domain.Tests;

public class ApplicationStatusTransitionsTests
{
    [Theory]
    [InlineData(ApplicationStatus.Applied, ApplicationStatus.UnderReview)]
    [InlineData(ApplicationStatus.UnderReview, ApplicationStatus.Shortlisted)]
    [InlineData(ApplicationStatus.Shortlisted, ApplicationStatus.InterviewScheduled)]
    [InlineData(ApplicationStatus.TechnicalRound, ApplicationStatus.Selected)]
    [InlineData(ApplicationStatus.Selected, ApplicationStatus.OfferReleased)]
    [InlineData(ApplicationStatus.OfferReleased, ApplicationStatus.Joined)]
    public void Legal_AllowsExpectedForwardTransitions(ApplicationStatus from, ApplicationStatus to)
    {
        ApplicationStatusTransitions.Legal[from].Should().Contain(to);
    }

    [Theory]
    [InlineData(ApplicationStatus.Applied, ApplicationStatus.Selected)]
    [InlineData(ApplicationStatus.Applied, ApplicationStatus.Joined)]
    [InlineData(ApplicationStatus.Shortlisted, ApplicationStatus.Applied)]
    [InlineData(ApplicationStatus.Rejected, ApplicationStatus.Applied)]
    public void Legal_RejectsIllegalTransitions(ApplicationStatus from, ApplicationStatus to)
    {
        ApplicationStatusTransitions.Legal[from].Should().NotContain(to);
    }

    [Theory]
    [InlineData(ApplicationStatus.Joined)]
    [InlineData(ApplicationStatus.Rejected)]
    [InlineData(ApplicationStatus.Withdrawn)]
    public void Legal_TerminalStatusesHaveNoOutgoingTransitions(ApplicationStatus terminal)
    {
        ApplicationStatusTransitions.Legal[terminal].Should().BeEmpty();
    }

    [Fact]
    public void Legal_EveryEnumMemberHasAnEntry()
    {
        foreach (ApplicationStatus status in Enum.GetValues<ApplicationStatus>())
            ApplicationStatusTransitions.Legal.Should().ContainKey(status);
    }

    [Fact]
    public void Legal_NoTransitionEverTargetsWithdrawn()
    {
        // Withdrawn is only reachable via JobApplicationService.WithdrawMyApplicationAsync, never
        // through the general status-update endpoint driven by this map.
        ApplicationStatusTransitions.Legal.Values.SelectMany(v => v).Should().NotContain(ApplicationStatus.Withdrawn);
    }

    [Fact]
    public void WithdrawableFrom_ExcludesTerminalStatuses()
    {
        ApplicationStatusTransitions.WithdrawableFrom.Should().NotContain(ApplicationStatus.Joined);
        ApplicationStatusTransitions.WithdrawableFrom.Should().NotContain(ApplicationStatus.Rejected);
        ApplicationStatusTransitions.WithdrawableFrom.Should().NotContain(ApplicationStatus.Withdrawn);
    }
}
