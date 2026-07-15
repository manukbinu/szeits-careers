using Szeits.Domain.Common;

namespace Szeits.Domain.Entities;

public class Skill : BaseEntity
{
    public string Name { get; set; } = null!;

    /// <summary>e.g. "Technical", "Soft Skill" — how the spec's separate "Skills" and
    /// "Technical Skills" AI-extraction targets both map onto one master list.</summary>
    public string? Category { get; set; }

    public ICollection<CandidateSkill> CandidateSkills { get; set; } = new List<CandidateSkill>();
    public ICollection<VacancyRequiredSkill> VacancyRequiredSkills { get; set; } = new List<VacancyRequiredSkill>();
}
