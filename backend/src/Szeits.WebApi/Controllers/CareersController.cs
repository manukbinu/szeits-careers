using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Szeits.Application.Common.Models;
using Szeits.Application.Features.Vacancies;
using Szeits.Application.Features.Vacancies.DTOs;
using Szeits.Domain.Enums;

namespace Szeits.WebApi.Controllers;

/// <summary>Public, unauthenticated careers portal — published vacancies only.</summary>
[ApiController]
[Route("api/v1/careers")]
[AllowAnonymous]
public class CareersController(IVacancyService vacancyService) : ControllerBase
{
    [HttpGet("vacancies")]
    public async Task<ActionResult<PagedResult<PublicVacancyListItemDto>>> GetVacancies(
        [FromQuery] long? departmentId, [FromQuery] EmploymentType? employmentType, [FromQuery] WorkMode? workMode, [FromQuery] string? location,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var result = await vacancyService.GetPublishedAsync(new PublicVacancyFilter(departmentId, employmentType, workMode, location), page, pageSize, cancellationToken);
        return Ok(result);
    }

    [HttpGet("vacancies/{slug}")]
    public async Task<ActionResult<PublicVacancyDetailDto>> GetVacancyBySlug(string slug, CancellationToken cancellationToken)
    {
        var vacancy = await vacancyService.GetPublishedBySlugAsync(slug, cancellationToken);
        return Ok(vacancy);
    }

    [HttpGet("departments")]
    public async Task<ActionResult<IReadOnlyList<PublicDepartmentDto>>> GetDepartments(CancellationToken cancellationToken)
    {
        var departments = await vacancyService.GetPublicDepartmentsAsync(cancellationToken);
        return Ok(departments);
    }
}
