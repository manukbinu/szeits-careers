using Szeits.Domain.Enums;

namespace Szeits.Application.Features.Applications.DTOs;

public record ApplicationStatusHistoryDto(ApplicationStatus? FromStatus, ApplicationStatus ToStatus, string ChangedByName, DateTime ChangedAt, string? Notes);

public record ApplicationDto(
    long Id,
    long VacancyId,
    string VacancyTitle,
    long CandidateId,
    string CandidateName,
    ApplicationStatus Status,
    DateTime AppliedAt,
    string? CoverLetter,
    string? RejectionReason,
    IReadOnlyList<ApplicationStatusHistoryDto> StatusHistory);

public record ApplicationListItemDto(
    long Id,
    long VacancyId,
    string VacancyTitle,
    long CandidateId,
    string CandidateName,
    ApplicationStatus Status,
    DateTime AppliedAt);

public record CreateApplicationRequest(string VacancySlug, string? CoverLetter);

public record UpdateApplicationStatusRequest(ApplicationStatus NewStatus, string? Notes, string? RejectionReason);

public record WithdrawApplicationRequest(string? Reason);
