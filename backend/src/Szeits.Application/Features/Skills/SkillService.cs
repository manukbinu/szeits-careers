using Szeits.Application.Common.Interfaces;
using Szeits.Application.Features.Skills.DTOs;
using Szeits.Domain.Entities;

namespace Szeits.Application.Features.Skills;

public class SkillService(IUnitOfWork unitOfWork) : ISkillService
{
    private const int SearchLimit = 20;

    public async Task<IReadOnlyList<SkillDto>> SearchAsync(string? term, CancellationToken cancellationToken = default)
    {
        var skills = string.IsNullOrWhiteSpace(term)
            ? await unitOfWork.Skills.ListAsync(take: SearchLimit, cancellationToken: cancellationToken)
            : await unitOfWork.Skills.ListAsync(s => s.Name.Contains(term), SearchLimit, cancellationToken);

        return skills.OrderBy(s => s.Name).Select(ToDto).ToList();
    }

    public async Task<SkillDto> CreateAsync(CreateSkillRequest request, CancellationToken cancellationToken = default)
    {
        var skill = await GetOrCreateAsync(request.Name, cancellationToken, request.Category);
        return ToDto(skill);
    }

    public Task<Skill> GetOrCreateAsync(string name, CancellationToken cancellationToken = default) =>
        GetOrCreateAsync(name, cancellationToken, category: null);

    private async Task<Skill> GetOrCreateAsync(string name, CancellationToken cancellationToken, string? category)
    {
        var trimmedName = name.Trim();
        var existing = await unitOfWork.Skills.FirstOrDefaultAsync(
            s => s.Name.ToLower() == trimmedName.ToLower(), cancellationToken);
        if (existing is not null) return existing;

        var skill = new Skill { Name = trimmedName, Category = category };
        await unitOfWork.Skills.AddAsync(skill, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return skill;
    }

    private static SkillDto ToDto(Skill skill) => new(skill.Id, skill.Name, skill.Category);
}
