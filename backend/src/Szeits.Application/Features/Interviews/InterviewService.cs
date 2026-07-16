using Szeits.Application.Common.Exceptions;
using Szeits.Application.Common.Interfaces;
using Szeits.Application.Features.Interviews.DTOs;
using Szeits.Application.Features.Notifications;
using Szeits.Domain.Constants;
using Szeits.Domain.Entities;
using Szeits.Domain.Enums;

namespace Szeits.Application.Features.Interviews;

public class InterviewService(
    IUnitOfWork unitOfWork, ICurrentUserService currentUserService, INotificationService notificationService, TimeProvider timeProvider) : IInterviewService
{
    public async Task<InterviewDto> ScheduleAsync(CreateInterviewRequest request, CancellationToken cancellationToken = default)
    {
        var application = await unitOfWork.Applications.GetByIdWithDetailsAsync(request.JobApplicationId, cancellationToken)
            ?? throw new NotFoundException(nameof(JobApplication), request.JobApplicationId);

        var interviewer = await unitOfWork.Employees.GetByIdAsync(request.PrimaryInterviewerEmployeeId, cancellationToken)
            ?? throw new NotFoundException(nameof(Employee), request.PrimaryInterviewerEmployeeId);

        var interview = new Interview
        {
            JobApplicationId = request.JobApplicationId,
            Round = request.Round,
            RoundCategory = request.RoundCategory,
            Mode = request.Mode,
            ScheduledAtUtc = request.ScheduledAtUtc,
            DurationMinutes = request.DurationMinutes,
            LocationOrMeetingLink = request.LocationOrMeetingLink,
            PrimaryInterviewerEmployeeId = request.PrimaryInterviewerEmployeeId,
            Status = InterviewStatus.Scheduled,
        };
        await unitOfWork.Interviews.AddAsync(interview, cancellationToken);

        await AdvanceApplicationStatusAsync(application, request.RoundCategory, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await notificationService.CreateAsync(
            application.Candidate.UserId, NotificationType.Interview, "Interview scheduled",
            $"An interview for \"{application.Vacancy.Title}\" is scheduled for {request.ScheduledAtUtc:g} UTC.", $"/candidate/applications/{application.Id}", cancellationToken);
        await notificationService.CreateAsync(
            interviewer.UserId, NotificationType.Interview, "You've been assigned an interview",
            $"You're interviewing a candidate for \"{application.Vacancy.Title}\" on {request.ScheduledAtUtc:g} UTC.", $"/interviews", cancellationToken);

        var withDetails = await unitOfWork.Interviews.GetByIdWithDetailsAsync(interview.Id, cancellationToken);
        return ToDto(withDetails!);
    }

    public async Task<InterviewDto> RecordFeedbackAsync(long id, RecordInterviewFeedbackRequest request, CancellationToken cancellationToken = default)
    {
        var interview = await unitOfWork.Interviews.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Interview), id);

        EnsureCanRecordFeedback(interview);

        interview.Feedback = request.Feedback;
        interview.Rating = request.Rating;
        interview.Outcome = request.Outcome;
        interview.Status = InterviewStatus.Completed;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToDto(interview);
    }

    public async Task CancelAsync(long id, CancelInterviewRequest request, CancellationToken cancellationToken = default)
    {
        var interview = await unitOfWork.Interviews.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Interview), id);

        interview.Status = InterviewStatus.Cancelled;
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<InterviewDto>> GetForApplicationAsync(long jobApplicationId, CancellationToken cancellationToken = default)
    {
        var interviews = await unitOfWork.Interviews.GetForApplicationAsync(jobApplicationId, cancellationToken);
        return interviews.Select(ToDto).ToList();
    }

    public async Task<IReadOnlyList<InterviewDto>> GetMineAsync(CancellationToken cancellationToken = default)
    {
        if (currentUserService.EmployeeId is { } employeeId)
        {
            var interviews = await unitOfWork.Interviews.GetForInterviewerAsync(employeeId, cancellationToken);
            return interviews.Select(ToDto).ToList();
        }

        if (currentUserService.CandidateId is { } candidateId)
        {
            var interviews = await unitOfWork.Interviews.GetForCandidateAsync(candidateId, cancellationToken);
            return interviews.Select(ToDto).ToList();
        }

        return [];
    }

    /// <summary>Interviewers may only record feedback on their own assigned interviews (see
    /// RolePermissionMatrix's ownership-checked comment on Employee's InterviewsRecordFeedback
    /// grant); staff roles holding the permission via SharedRecruitmentAndEmployeeManagement
    /// aren't restricted to their own assignments.</summary>
    private void EnsureCanRecordFeedback(Interview interview)
    {
        var isStaff = currentUserService.IsInRole(RoleNames.SuperAdmin) || currentUserService.IsInRole(RoleNames.HR) || currentUserService.IsInRole(RoleNames.Admin);
        if (isStaff) return;

        if (currentUserService.EmployeeId != interview.PrimaryInterviewerEmployeeId)
            throw new ForbiddenAccessException("You can only record feedback for interviews you are the interviewer on.");
    }

    /// <summary>Best-effort: advances JobApplication.Status to reflect the newly-scheduled
    /// interview round when that's a legal ApplicationStatusTransitions move; silently no-ops
    /// otherwise (e.g. scheduling a second Technical round while already in TechnicalRound)
    /// rather than blocking interview scheduling on the application's exact current status.</summary>
    private async Task AdvanceApplicationStatusAsync(JobApplication application, RoundCategory roundCategory, CancellationToken cancellationToken)
    {
        var target = application.Status switch
        {
            ApplicationStatus.Shortlisted => ApplicationStatus.InterviewScheduled,
            ApplicationStatus.InterviewScheduled => roundCategory == RoundCategory.HR ? ApplicationStatus.HRRound : ApplicationStatus.TechnicalRound,
            _ => (ApplicationStatus?)null,
        };

        if (target is null || !ApplicationStatusTransitions.Legal.TryGetValue(application.Status, out var legalNext) || !legalNext.Contains(target.Value))
            return;

        var fromStatus = application.Status;
        application.Status = target.Value;
        application.CurrentStageChangedAt = timeProvider.GetUtcNow().UtcDateTime;
        application.StatusHistory.Add(new ApplicationStatusHistory
        {
            JobApplicationId = application.Id,
            FromStatus = fromStatus,
            ToStatus = target.Value,
            ChangedByUserId = currentUserService.UserId!.Value,
            ChangedAt = timeProvider.GetUtcNow().UtcDateTime,
            Notes = "Interview scheduled",
        });
    }

    private static InterviewDto ToDto(Interview i) => new(
        i.Id, i.JobApplicationId, i.JobApplication.Vacancy.Title, $"{i.JobApplication.Candidate.User.FirstName} {i.JobApplication.Candidate.User.LastName}",
        i.Round, i.RoundCategory, i.Mode, i.ScheduledAtUtc, i.DurationMinutes, i.LocationOrMeetingLink,
        i.PrimaryInterviewerEmployeeId, $"{i.PrimaryInterviewerEmployee.User.FirstName} {i.PrimaryInterviewerEmployee.User.LastName}",
        i.Status, i.Feedback, i.Rating, i.Outcome);
}
