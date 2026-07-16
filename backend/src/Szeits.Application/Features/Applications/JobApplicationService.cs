using Szeits.Application.Common.Exceptions;
using Szeits.Application.Common.Interfaces;
using Szeits.Application.Common.Models;
using Szeits.Application.Features.Applications.DTOs;
using Szeits.Application.Features.Notifications;
using Szeits.Domain.Constants;
using Szeits.Domain.Entities;
using Szeits.Domain.Enums;

namespace Szeits.Application.Features.Applications;

public class JobApplicationService(
    IUnitOfWork unitOfWork, ICurrentUserService currentUserService, INotificationService notificationService, TimeProvider timeProvider) : IJobApplicationService
{
    public async Task<ApplicationDto> ApplyAsync(CreateApplicationRequest request, CancellationToken cancellationToken = default)
    {
        var candidateId = currentUserService.CandidateId
            ?? throw new ForbiddenAccessException("This account has no candidate profile.");

        var vacancy = await unitOfWork.Vacancies.FirstOrDefaultAsync(v => v.Slug == request.VacancySlug && v.Status == VacancyStatus.Published, cancellationToken)
            ?? throw new NotFoundException(nameof(Vacancy), request.VacancySlug);

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var existing = await unitOfWork.Applications.FirstOrDefaultAsync(a => a.VacancyId == vacancy.Id && a.CandidateId == candidateId, cancellationToken);

        JobApplication application;
        if (existing is null)
        {
            application = new JobApplication
            {
                VacancyId = vacancy.Id,
                CandidateId = candidateId,
                Status = ApplicationStatus.Applied,
                AppliedAt = now,
                CoverLetter = request.CoverLetter,
                Source = CandidateSource.AppliedViaPortal,
                CurrentStageChangedAt = now,
            };
            await unitOfWork.Applications.AddAsync(application, cancellationToken);
        }
        else if (existing.Status == ApplicationStatus.Withdrawn)
        {
            // The unique (VacancyId, CandidateId) index means a re-application after withdrawal
            // must reactivate the existing row rather than insert a second one.
            application = existing;
            application.Status = ApplicationStatus.Applied;
            application.AppliedAt = now;
            application.CoverLetter = request.CoverLetter;
            application.CurrentStageChangedAt = now;
            application.RejectionReason = null;
            application.ReviewedByUserId = null;
        }
        else
        {
            throw new ConflictException("You have already applied to this vacancy.");
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        await AddHistoryAsync(application.Id, existing?.Status == ApplicationStatus.Withdrawn ? ApplicationStatus.Withdrawn : null, ApplicationStatus.Applied,
            existing?.Status == ApplicationStatus.Withdrawn ? "Re-applied after withdrawal" : null, cancellationToken);

        await NotifyHiringManagerOfNewApplicationAsync(vacancy, cancellationToken);

        return await GetByIdAsync(application.Id, cancellationToken);
    }

    public async Task<IReadOnlyList<ApplicationListItemDto>> GetMyApplicationsAsync(CancellationToken cancellationToken = default)
    {
        var candidateId = currentUserService.CandidateId
            ?? throw new ForbiddenAccessException("This account has no candidate profile.");

        var applications = await unitOfWork.Applications.GetForCandidateAsync(candidateId, cancellationToken);
        return applications.Select(ToListItemDto).ToList();
    }

    public async Task WithdrawMyApplicationAsync(long id, WithdrawApplicationRequest request, CancellationToken cancellationToken = default)
    {
        var candidateId = currentUserService.CandidateId
            ?? throw new ForbiddenAccessException("This account has no candidate profile.");

        var application = await unitOfWork.Applications.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(JobApplication), id);

        if (application.CandidateId != candidateId)
            throw new ForbiddenAccessException("You can only withdraw your own applications.");

        if (!ApplicationStatusTransitions.WithdrawableFrom.Contains(application.Status))
            throw new ConflictException($"An application with status '{application.Status}' cannot be withdrawn.");

        var fromStatus = application.Status;
        application.Status = ApplicationStatus.Withdrawn;
        application.CurrentStageChangedAt = timeProvider.GetUtcNow().UtcDateTime;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await AddHistoryAsync(id, fromStatus, ApplicationStatus.Withdrawn, request.Reason, cancellationToken);
    }

    public async Task<PagedResult<ApplicationListItemDto>> GetPipelineAsync(long? vacancyId, ApplicationStatus? status, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var paged = await unitOfWork.Applications.GetPagedForStaffAsync(vacancyId, status, pageNumber, pageSize, cancellationToken);
        return new PagedResult<ApplicationListItemDto>
        {
            Items = paged.Items.Select(ToListItemDto).ToList(),
            PageNumber = paged.PageNumber,
            PageSize = paged.PageSize,
            TotalCount = paged.TotalCount,
        };
    }

    public async Task<ApplicationDto> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var application = await unitOfWork.Applications.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(JobApplication), id);
        return ToDto(application);
    }

    public async Task<ApplicationDto> UpdateStatusAsync(long id, UpdateApplicationStatusRequest request, CancellationToken cancellationToken = default)
    {
        var application = await unitOfWork.Applications.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(JobApplication), id);

        if (!ApplicationStatusTransitions.Legal.TryGetValue(application.Status, out var legalNext) || !legalNext.Contains(request.NewStatus))
            throw new ConflictException($"Cannot move an application from '{application.Status}' to '{request.NewStatus}'.");

        EnsureTargetStatusPermission(request.NewStatus);

        var fromStatus = application.Status;
        application.Status = request.NewStatus;
        application.CurrentStageChangedAt = timeProvider.GetUtcNow().UtcDateTime;
        application.ReviewedByUserId = currentUserService.UserId;
        if (request.NewStatus == ApplicationStatus.Rejected) application.RejectionReason = request.RejectionReason;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await AddHistoryAsync(id, fromStatus, request.NewStatus, request.Notes, cancellationToken);
        await NotifyCandidateOfStatusChangeAsync(application, cancellationToken);

        return await GetByIdAsync(id, cancellationToken);
    }

    private async Task NotifyHiringManagerOfNewApplicationAsync(Vacancy vacancy, CancellationToken cancellationToken)
    {
        if (vacancy.HiringManagerEmployeeId is not { } employeeId) return;

        var hiringManager = await unitOfWork.Employees.GetByIdAsync(employeeId, cancellationToken);
        if (hiringManager is null) return;

        await notificationService.CreateAsync(
            hiringManager.UserId, NotificationType.NewApplication,
            "New application received", $"A new candidate applied to \"{vacancy.Title}\".", $"/applications/{vacancy.Id}", cancellationToken);
    }

    private async Task NotifyCandidateOfStatusChangeAsync(JobApplication application, CancellationToken cancellationToken)
    {
        (NotificationType Type, string Title, string Message)? notification = application.Status switch
        {
            ApplicationStatus.Selected => (NotificationType.CandidateApproval, "You've been selected!", $"You've been selected for \"{application.Vacancy.Title}\"."),
            ApplicationStatus.Rejected => (NotificationType.CandidateRejection, "Application update", $"Your application for \"{application.Vacancy.Title}\" was not successful."),
            _ => null,
        };
        if (notification is null) return;

        await notificationService.CreateAsync(
            application.Candidate.UserId, notification.Value.Type, notification.Value.Title, notification.Value.Message,
            $"/candidate/applications/{application.Id}", cancellationToken);
    }

    private void EnsureTargetStatusPermission(ApplicationStatus newStatus)
    {
        var requiredPermission = newStatus switch
        {
            ApplicationStatus.Shortlisted => PermissionCodes.ApplicationsShortlist,
            ApplicationStatus.Selected => PermissionCodes.ApplicationsApprove,
            ApplicationStatus.Rejected => PermissionCodes.ApplicationsReject,
            _ => (string?)null,
        };

        if (requiredPermission is not null && !currentUserService.HasPermission(requiredPermission))
            throw new ForbiddenAccessException($"You do not have permission to move an application to '{newStatus}'.");
    }

    // ApplicationStatusHistory has no dedicated IUnitOfWork exposure (not needed elsewhere) —
    // added via the tracked JobApplication's own StatusHistory collection instead.
    private async Task AddHistoryAsync(long applicationId, ApplicationStatus? fromStatus, ApplicationStatus toStatus, string? notes, CancellationToken cancellationToken)
    {
        var application = await unitOfWork.Applications.GetByIdAsync(applicationId, cancellationToken);
        application?.StatusHistory.Add(new ApplicationStatusHistory
        {
            JobApplicationId = applicationId,
            FromStatus = fromStatus,
            ToStatus = toStatus,
            ChangedByUserId = currentUserService.UserId!.Value,
            ChangedAt = timeProvider.GetUtcNow().UtcDateTime,
            Notes = notes,
        });
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static ApplicationListItemDto ToListItemDto(JobApplication a) => new(
        a.Id, a.VacancyId, a.Vacancy.Title, a.CandidateId, $"{a.Candidate.User.FirstName} {a.Candidate.User.LastName}", a.Status, a.AppliedAt);

    private static ApplicationDto ToDto(JobApplication a) => new(
        a.Id, a.VacancyId, a.Vacancy.Title, a.CandidateId, $"{a.Candidate.User.FirstName} {a.Candidate.User.LastName}",
        a.Status, a.AppliedAt, a.CoverLetter, a.RejectionReason,
        a.StatusHistory.OrderBy(h => h.ChangedAt)
            .Select(h => new ApplicationStatusHistoryDto(h.FromStatus, h.ToStatus, $"{h.ChangedByUser.FirstName} {h.ChangedByUser.LastName}", h.ChangedAt, h.Notes))
            .ToList());
}
