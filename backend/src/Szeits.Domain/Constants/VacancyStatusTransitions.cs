using Szeits.Domain.Enums;

namespace Szeits.Domain.Constants;

/// <summary>Legal next-states for each VacancyStatus, same Dictionary shape as
/// RolePermissionMatrix. Enforced by VacancyService's Publish/Close/Archive methods — an
/// attempted transition not listed here throws ConflictException.</summary>
public static class VacancyStatusTransitions
{
    public static readonly IReadOnlyDictionary<VacancyStatus, VacancyStatus[]> Legal = new Dictionary<VacancyStatus, VacancyStatus[]>
    {
        [VacancyStatus.Draft] = [VacancyStatus.Published, VacancyStatus.Archived],
        [VacancyStatus.Published] = [VacancyStatus.Closed, VacancyStatus.Archived],
        [VacancyStatus.Closed] = [VacancyStatus.Published, VacancyStatus.Archived],
        [VacancyStatus.Archived] = [],
    };
}
