using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Szeits.Application.Common.Models;
using Szeits.Application.Features.Vacancies;
using Szeits.Application.Features.Vacancies.DTOs;
using Szeits.Domain.Constants;
using Szeits.Domain.Enums;

namespace Szeits.WebApi.Controllers;

/// <summary>Staff-facing vacancy management. Public browsing lives on CareersController.</summary>
[ApiController]
[Route("api/v1/vacancies")]
[Authorize]
public class VacanciesController(IVacancyService vacancyService) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PermissionCodes.VacanciesView)]
    public async Task<ActionResult<PagedResult<VacancyListItemDto>>> GetAll(
        [FromQuery] long? departmentId, [FromQuery] VacancyStatus? status, [FromQuery] string? search,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var result = await vacancyService.GetAllAsync(new VacancyFilter(departmentId, status, search), page, pageSize, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:long}")]
    [Authorize(Policy = PermissionCodes.VacanciesView)]
    public async Task<ActionResult<VacancyDto>> GetById(long id, CancellationToken cancellationToken)
    {
        var vacancy = await vacancyService.GetByIdAsync(id, cancellationToken);
        return Ok(vacancy);
    }

    [HttpPost]
    [Authorize(Policy = PermissionCodes.VacanciesCreate)]
    public async Task<ActionResult<VacancyDto>> Create(CreateVacancyRequest request, CancellationToken cancellationToken)
    {
        var vacancy = await vacancyService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = vacancy.Id }, vacancy);
    }

    [HttpPut("{id:long}")]
    [Authorize(Policy = PermissionCodes.VacanciesEdit)]
    public async Task<ActionResult<VacancyDto>> Update(long id, UpdateVacancyRequest request, CancellationToken cancellationToken)
    {
        var vacancy = await vacancyService.UpdateAsync(id, request, cancellationToken);
        return Ok(vacancy);
    }

    [HttpPut("{id:long}/publish")]
    [Authorize(Policy = PermissionCodes.VacanciesPublish)]
    public async Task<ActionResult<VacancyDto>> Publish(long id, CancellationToken cancellationToken)
    {
        var vacancy = await vacancyService.PublishAsync(id, cancellationToken);
        return Ok(vacancy);
    }

    [HttpPut("{id:long}/close")]
    [Authorize(Policy = PermissionCodes.VacanciesClose)]
    public async Task<ActionResult<VacancyDto>> Close(long id, CancellationToken cancellationToken)
    {
        var vacancy = await vacancyService.CloseAsync(id, cancellationToken);
        return Ok(vacancy);
    }

    [HttpPut("{id:long}/archive")]
    [Authorize(Policy = PermissionCodes.VacanciesArchive)]
    public async Task<ActionResult<VacancyDto>> Archive(long id, CancellationToken cancellationToken)
    {
        var vacancy = await vacancyService.ArchiveAsync(id, cancellationToken);
        return Ok(vacancy);
    }

    [HttpDelete("{id:long}")]
    [Authorize(Policy = PermissionCodes.VacanciesDelete)]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        await vacancyService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
