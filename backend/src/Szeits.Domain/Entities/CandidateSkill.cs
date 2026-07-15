using Szeits.Domain.Common;
using Szeits.Domain.Enums;

namespace Szeits.Domain.Entities;

public class CandidateSkill : BaseEntity
{
    public long CandidateId { get; set; }
    public Candidate Candidate { get; set; } = null!;

    public long SkillId { get; set; }
    public Skill Skill { get; set; } = null!;

    public ProficiencyLevel? ProficiencyLevel { get; set; }
    public decimal? YearsOfExperience { get; set; }
}
