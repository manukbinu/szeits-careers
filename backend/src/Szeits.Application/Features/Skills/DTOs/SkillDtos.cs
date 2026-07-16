namespace Szeits.Application.Features.Skills.DTOs;

public record SkillDto(long Id, string Name, string? Category);

public record CreateSkillRequest(string Name, string? Category);
