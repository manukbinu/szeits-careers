using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Szeits.Application.Common.Models;
using Szeits.Application.Features.Applications;
using Szeits.Application.Features.Applications.DTOs;
using Szeits.Domain.Constants;
using Szeits.Domain.Enums;

namespace Szeits.WebApi.Controllers;

[ApiController]
[Route("api/v1/applications")]
[Authorize]
public class JobApplicationsController(IJobApplicationService applicationService) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = PermissionCodes.ApplicationsCreateOwn)]
    public async Task<ActionResult<ApplicationDto>> Apply(CreateApplicationRequest request, CancellationToken cancellationToken)
    {
        var application = await applicationService.ApplyAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = application.Id }, application);
    }

    [HttpGet("me")]
    [Authorize(Policy = PermissionCodes.ApplicationsViewOwn)]
    public async Task<ActionResult<IReadOnlyList<ApplicationListItemDto>>> GetMine(CancellationToken cancellationToken)
    {
        var applications = await applicationService.GetMyApplicationsAsync(cancellationToken);
        return Ok(applications);
    }

    [HttpPut("{id:long}/withdraw")]
    [Authorize(Policy = PermissionCodes.ApplicationsWithdrawOwn)]
    public async Task<IActionResult> Withdraw(long id, WithdrawApplicationRequest request, CancellationToken cancellationToken)
    {
        await applicationService.WithdrawMyApplicationAsync(id, request, cancellationToken);
        return NoContent();
    }

    [HttpGet]
    [Authorize(Policy = PermissionCodes.ApplicationsReview)]
    public async Task<ActionResult<PagedResult<ApplicationListItemDto>>> GetPipeline(
        [FromQuery] long? vacancyId, [FromQuery] ApplicationStatus? status, [FromQuery] int page = 1, [FromQuery] int pageSize = 50, CancellationToken cancellationToken = default)
    {
        var result = await applicationService.GetPipelineAsync(vacancyId, status, page, pageSize, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:long}")]
    [Authorize(Policy = PermissionCodes.ApplicationsReview)]
    public async Task<ActionResult<ApplicationDto>> GetById(long id, CancellationToken cancellationToken)
    {
        var application = await applicationService.GetByIdAsync(id, cancellationToken);
        return Ok(application);
    }

    [HttpPut("{id:long}/status")]
    [Authorize(Policy = PermissionCodes.ApplicationsReview)]
    public async Task<ActionResult<ApplicationDto>> UpdateStatus(long id, UpdateApplicationStatusRequest request, CancellationToken cancellationToken)
    {
        var application = await applicationService.UpdateStatusAsync(id, request, cancellationToken);
        return Ok(application);
    }
}
