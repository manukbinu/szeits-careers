using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Szeits.Application.Features.Interviews;
using Szeits.Application.Features.Interviews.DTOs;
using Szeits.Domain.Constants;

namespace Szeits.WebApi.Controllers;

[ApiController]
[Route("api/v1/interviews")]
[Authorize]
public class InterviewsController(IInterviewService interviewService) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = PermissionCodes.InterviewsSchedule)]
    public async Task<ActionResult<InterviewDto>> Schedule(CreateInterviewRequest request, CancellationToken cancellationToken)
    {
        var interview = await interviewService.ScheduleAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetForApplication), new { jobApplicationId = interview.JobApplicationId }, interview);
    }

    [HttpPut("{id:long}/feedback")]
    [Authorize(Policy = PermissionCodes.InterviewsRecordFeedback)]
    public async Task<ActionResult<InterviewDto>> RecordFeedback(long id, RecordInterviewFeedbackRequest request, CancellationToken cancellationToken)
    {
        var interview = await interviewService.RecordFeedbackAsync(id, request, cancellationToken);
        return Ok(interview);
    }

    [HttpPut("{id:long}/cancel")]
    [Authorize(Policy = PermissionCodes.InterviewsCancel)]
    public async Task<IActionResult> Cancel(long id, CancelInterviewRequest request, CancellationToken cancellationToken)
    {
        await interviewService.CancelAsync(id, request, cancellationToken);
        return NoContent();
    }

    [HttpGet]
    [Authorize(Policy = PermissionCodes.ApplicationsReview)]
    public async Task<ActionResult<IReadOnlyList<InterviewDto>>> GetForApplication([FromQuery] long jobApplicationId, CancellationToken cancellationToken)
    {
        var interviews = await interviewService.GetForApplicationAsync(jobApplicationId, cancellationToken);
        return Ok(interviews);
    }

    [HttpGet("mine")]
    public async Task<ActionResult<IReadOnlyList<InterviewDto>>> GetMine(CancellationToken cancellationToken)
    {
        var interviews = await interviewService.GetMineAsync(cancellationToken);
        return Ok(interviews);
    }
}
