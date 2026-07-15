using Szeits.Domain.Common;

namespace Szeits.Domain.Entities;

public class VacancyRequiredSkill : BaseEntity
{
    public long VacancyId { get; set; }
    public Vacancy Vacancy { get; set; } = null!;

    public long SkillId { get; set; }
    public Skill Skill { get; set; } = null!;

    /// <summary>true = Required Skill, false = Preferred Skill (spec's two distinct lists,
    /// captured on one junction table).</summary>
    public bool IsRequired { get; set; } = true;
}
