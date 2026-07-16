using Szeits.Domain.Enums;

namespace Szeits.Application.Features.Interviews.DTOs;

public record InterviewDto(
    long Id,
    long JobApplicationId,
    string VacancyTitle,
    string CandidateName,
    int Round,
    RoundCategory RoundCategory,
    InterviewMode Mode,
    DateTime ScheduledAtUtc,
    int DurationMinutes,
    string? LocationOrMeetingLink,
    long PrimaryInterviewerEmployeeId,
    string InterviewerName,
    InterviewStatus Status,
    string? Feedback,
    int? Rating,
    InterviewOutcome? Outcome);

public record CreateInterviewRequest(
    long JobApplicationId,
    int Round,
    RoundCategory RoundCategory,
    InterviewMode Mode,
    DateTime ScheduledAtUtc,
    int DurationMinutes,
    string? LocationOrMeetingLink,
    long PrimaryInterviewerEmployeeId);

public record RecordInterviewFeedbackRequest(string Feedback, int Rating, InterviewOutcome Outcome);

public record CancelInterviewRequest(string? Reason);
