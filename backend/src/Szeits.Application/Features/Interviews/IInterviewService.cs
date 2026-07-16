using Szeits.Application.Features.Interviews.DTOs;

namespace Szeits.Application.Features.Interviews;

public interface IInterviewService
{
    Task<InterviewDto> ScheduleAsync(CreateInterviewRequest request, CancellationToken cancellationToken = default);

    Task<InterviewDto> RecordFeedbackAsync(long id, RecordInterviewFeedbackRequest request, CancellationToken cancellationToken = default);

    Task CancelAsync(long id, CancelInterviewRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<InterviewDto>> GetForApplicationAsync(long jobApplicationId, CancellationToken cancellationToken = default);

    /// <summary>Resolves "mine" by role: Employee → interviews where they're the interviewer, Candidate → interviews on their own applications.</summary>
    Task<IReadOnlyList<InterviewDto>> GetMineAsync(CancellationToken cancellationToken = default);
}
