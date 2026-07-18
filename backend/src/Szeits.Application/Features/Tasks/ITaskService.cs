using Szeits.Application.Features.Tasks.DTOs;
using Szeits.Domain.Enums;

namespace Szeits.Application.Features.Tasks;

public interface ITaskService
{
    Task<IReadOnlyList<TaskListItemDto>> GetBoardAsync(long? projectId, TaskItemStatus? status, long? assignedToEmployeeId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TaskListItemDto>> GetMyBoardAsync(CancellationToken cancellationToken = default);

    Task<TaskDto> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    Task<TaskDto> CreateAsync(CreateTaskRequest request, CancellationToken cancellationToken = default);

    Task<TaskDto> UpdateAsync(long id, UpdateTaskRequest request, CancellationToken cancellationToken = default);

    Task<TaskDto> UpdateStatusAsync(long id, UpdateTaskStatusRequest request, CancellationToken cancellationToken = default);

    Task<TaskDto> UpdateProgressAsync(long id, UpdateTaskProgressRequest request, CancellationToken cancellationToken = default);

    Task<TaskCommentDto> AddCommentAsync(long id, CreateTaskCommentRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TaskCommentDto>> GetCommentsAsync(long id, CancellationToken cancellationToken = default);

    Task DeleteAsync(long id, CancellationToken cancellationToken = default);
}
