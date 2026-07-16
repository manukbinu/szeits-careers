using FluentAssertions;
using Szeits.Domain.Constants;
using Szeits.Domain.Enums;

namespace Szeits.Domain.Tests;

public class VacancyStatusTransitionsTests
{
    [Theory]
    [InlineData(VacancyStatus.Draft, VacancyStatus.Published)]
    [InlineData(VacancyStatus.Draft, VacancyStatus.Archived)]
    [InlineData(VacancyStatus.Published, VacancyStatus.Closed)]
    [InlineData(VacancyStatus.Closed, VacancyStatus.Published)]
    public void Legal_AllowsExpectedTransitions(VacancyStatus from, VacancyStatus to)
    {
        VacancyStatusTransitions.Legal[from].Should().Contain(to);
    }

    [Fact]
    public void Legal_ArchivedIsTerminal()
    {
        VacancyStatusTransitions.Legal[VacancyStatus.Archived].Should().BeEmpty();
    }

    [Fact]
    public void Legal_DraftCannotGoDirectlyToClosed()
    {
        VacancyStatusTransitions.Legal[VacancyStatus.Draft].Should().NotContain(VacancyStatus.Closed);
    }

    [Fact]
    public void Legal_EveryEnumMemberHasAnEntry()
    {
        foreach (VacancyStatus status in Enum.GetValues<VacancyStatus>())
            VacancyStatusTransitions.Legal.Should().ContainKey(status);
    }
}
