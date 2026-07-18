using Szeits.Application.Common.Models;
using Szeits.Application.Features.Candidates.DTOs;

namespace Szeits.Application.Features.Candidates;

public interface ICandidateService
{
    Task<CandidateProfileDto> GetMyProfileAsync(CancellationToken cancellationToken = default);

    Task<CandidateProfileDto> UpdateMyProfileAsync(UpdateCandidateProfileRequest request, CancellationToken cancellationToken = default);

    /// <summary>Parses the uploaded resume via IResumeParser and writes best-effort extracted
    /// fields directly onto the candidate's row (no separate staging concept) for the frontend
    /// to prefill the review step. Does not set ResumeParseStatus to ManuallyReviewed — only
    /// UpdateMyProfileAsync (the candidate's own explicit save) does that.</summary>
    Task<CandidateProfileDto> UploadMyResumeAsync(Stream fileContent, string fileName, string contentType, CancellationToken cancellationToken = default);

    Task<(Stream Content, string FileName)> GetMyResumeStreamAsync(CancellationToken cancellationToken = default);

    Task<PagedResult<CandidateListItemDto>> SearchAsync(CandidateSearchFilter filter, int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<CandidateProfileDto> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>Staff edit — does NOT touch ResumeParseStatus (only the candidate's own save
    /// confirms their own onboarding).</summary>
    Task<CandidateProfileDto> UpdateAsync(long id, UpdateCandidateProfileRequest request, CancellationToken cancellationToken = default);

    Task<(Stream Content, string FileName)> GetResumeStreamAsync(long id, CancellationToken cancellationToken = default);

    Task DeleteAsync(long id, CancellationToken cancellationToken = default);
}
