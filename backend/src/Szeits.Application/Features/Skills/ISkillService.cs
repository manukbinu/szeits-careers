using Szeits.Application.Features.Skills.DTOs;
using Szeits.Domain.Entities;

namespace Szeits.Application.Features.Skills;

public interface ISkillService
{
    Task<IReadOnlyList<SkillDto>> SearchAsync(string? term, CancellationToken cancellationToken = default);

    Task<SkillDto> CreateAsync(CreateSkillRequest request, CancellationToken cancellationToken = default);

    /// <summary>Case-insensitive get-or-create, used internally by Vacancy/Candidate services
    /// when a skill name doesn't match an existing row (inline skill creation).</summary>
    Task<Skill> GetOrCreateAsync(string name, CancellationToken cancellationToken = default);
}
