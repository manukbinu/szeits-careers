using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Szeits.Application.Features.Skills;
using Szeits.Application.Features.Skills.DTOs;

namespace Szeits.WebApi.Controllers;

/// <summary>Shared reference vocabulary, not an access-controlled resource — bare [Authorize]
/// (any authenticated role). Real access control lives on the parent action (editing a vacancy
/// needs vacancies.edit; editing your own profile needs profile.editOwn).</summary>
[ApiController]
[Route("api/v1/skills")]
[Authorize]
public class SkillsController(ISkillService skillService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SkillDto>>> Search([FromQuery] string? term, CancellationToken cancellationToken)
    {
        var skills = await skillService.SearchAsync(term, cancellationToken);
        return Ok(skills);
    }

    [HttpPost]
    public async Task<ActionResult<SkillDto>> Create(CreateSkillRequest request, CancellationToken cancellationToken)
    {
        var skill = await skillService.CreateAsync(request, cancellationToken);
        return Ok(skill);
    }
}
