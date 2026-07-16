using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Szeits.Application.Features.Deliverables;
using Szeits.Application.Features.Deliverables.DTOs;
using Szeits.Domain.Constants;

namespace Szeits.WebApi.Controllers;

[ApiController]
[Route("api/v1")]
[Authorize]
public class DeliverablesController(IDeliverableService deliverableService) : ControllerBase
{
    private static readonly FileExtensionContentTypeProvider ContentTypeProvider = new();

    [HttpPost("tasks/{taskId:long}/deliverables")]
    [Authorize(Policy = PermissionCodes.DeliverablesSubmit)]
    [RequestSizeLimit(21 * 1024 * 1024)]
    public async Task<ActionResult<DeliverableDto>> Submit(long taskId, IFormFile file, [FromForm] string? description, CancellationToken cancellationToken)
    {
        await using var stream = file.OpenReadStream();
        var contentType = string.IsNullOrWhiteSpace(file.ContentType)
            ? (ContentTypeProvider.TryGetContentType(file.FileName, out var resolved) ? resolved : "application/octet-stream")
            : file.ContentType;
        var deliverable = await deliverableService.SubmitAsync(taskId, stream, file.FileName, contentType, description, cancellationToken);
        return Ok(deliverable);
    }

    [HttpGet("tasks/{taskId:long}/deliverables")]
    public async Task<ActionResult<IReadOnlyList<DeliverableDto>>> GetForTask(long taskId, CancellationToken cancellationToken)
    {
        var deliverables = await deliverableService.GetForTaskAsync(taskId, cancellationToken);
        return Ok(deliverables);
    }

    [HttpPut("deliverables/{id:long}/review")]
    [Authorize(Policy = PermissionCodes.DeliverablesReview)]
    public async Task<ActionResult<DeliverableDto>> Review(long id, ReviewDeliverableRequest request, CancellationToken cancellationToken)
    {
        var deliverable = await deliverableService.ReviewAsync(id, request, cancellationToken);
        return Ok(deliverable);
    }

    [HttpGet("deliverables/{id:long}/download")]
    public async Task<IActionResult> Download(long id, CancellationToken cancellationToken)
    {
        var (content, fileName, contentType) = await deliverableService.DownloadAsync(id, cancellationToken);
        return File(content, contentType, fileName);
    }
}
