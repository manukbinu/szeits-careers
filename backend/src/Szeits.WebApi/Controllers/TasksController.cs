using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Szeits.Application.Features.Tasks;
using Szeits.Application.Features.Tasks.DTOs;
using Szeits.Domain.Constants;
using Szeits.Domain.Enums;

namespace Szeits.WebApi.Controllers;

[ApiController]
[Route("api/v1/tasks")]
[Authorize]
public class TasksController(ITaskService taskService) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PermissionCodes.TasksViewAll)]
    public async Task<ActionResult<IReadOnlyList<TaskListItemDto>>> GetBoard(
        [FromQuery] long? projectId, [FromQuery] TaskItemStatus? status, [FromQuery] long? assignedToEmployeeId, CancellationToken cancellationToken)
    {
        var tasks = await taskService.GetBoardAsync(projectId, status, assignedToEmployeeId, cancellationToken);
        return Ok(tasks);
    }

    [HttpGet("me")]
    [Authorize(Policy = PermissionCodes.TasksViewOwn)]
    public async Task<ActionResult<IReadOnlyList<TaskListItemDto>>> GetMyBoard(CancellationToken cancellationToken)
    {
        var tasks = await taskService.GetMyBoardAsync(cancellationToken);
        return Ok(tasks);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<TaskDto>> GetById(long id, CancellationToken cancellationToken)
    {
        var task = await taskService.GetByIdAsync(id, cancellationToken);
        return Ok(task);
    }

    [HttpPost]
    [Authorize(Policy = PermissionCodes.TasksCreate)]
    public async Task<ActionResult<TaskDto>> Create(CreateTaskRequest request, CancellationToken cancellationToken)
    {
        var task = await taskService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
    }

    [HttpPut("{id:long}")]
    [Authorize(Policy = PermissionCodes.TasksEdit)]
    public async Task<ActionResult<TaskDto>> Update(long id, UpdateTaskRequest request, CancellationToken cancellationToken)
    {
        var task = await taskService.UpdateAsync(id, request, cancellationToken);
        return Ok(task);
    }

    [HttpPut("{id:long}/status")]
    public async Task<ActionResult<TaskDto>> UpdateStatus(long id, UpdateTaskStatusRequest request, CancellationToken cancellationToken)
    {
        var task = await taskService.UpdateStatusAsync(id, request, cancellationToken);
        return Ok(task);
    }

    [HttpPut("{id:long}/progress")]
    [Authorize(Policy = PermissionCodes.TasksUpdateOwnStatus)]
    public async Task<ActionResult<TaskDto>> UpdateProgress(long id, UpdateTaskProgressRequest request, CancellationToken cancellationToken)
    {
        var task = await taskService.UpdateProgressAsync(id, request, cancellationToken);
        return Ok(task);
    }

    [HttpPost("{id:long}/comments")]
    [Authorize(Policy = PermissionCodes.TasksComment)]
    public async Task<ActionResult<TaskCommentDto>> AddComment(long id, CreateTaskCommentRequest request, CancellationToken cancellationToken)
    {
        var comment = await taskService.AddCommentAsync(id, request, cancellationToken);
        return Ok(comment);
    }

    [HttpGet("{id:long}/comments")]
    public async Task<ActionResult<IReadOnlyList<TaskCommentDto>>> GetComments(long id, CancellationToken cancellationToken)
    {
        var comments = await taskService.GetCommentsAsync(id, cancellationToken);
        return Ok(comments);
    }

    [HttpDelete("{id:long}")]
    [Authorize(Policy = PermissionCodes.TasksDelete)]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        await taskService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
