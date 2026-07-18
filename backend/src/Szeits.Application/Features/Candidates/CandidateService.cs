using FluentValidation;
using FluentValidation.Results;
using Szeits.Application.Common.Exceptions;
using Szeits.Application.Common.Interfaces;
using Szeits.Application.Common.Models;
using Szeits.Application.Features.Candidates.DTOs;
using Szeits.Application.Features.Skills;
using Szeits.Domain.Entities;
using Szeits.Domain.Enums;

namespace Szeits.Application.Features.Candidates;

public class CandidateService(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService,
    IResumeParser resumeParser,
    IFileStorageService fileStorageService,
    ISkillService skillService,
    TimeProvider timeProvider) : ICandidateService
{
    private static readonly string[] AllowedResumeExtensions = [".pdf", ".docx"];
    private const long MaxResumeSizeBytes = 5 * 1024 * 1024;
    private const string ResumeContainer = "resumes";

    public async Task<CandidateProfileDto> GetMyProfileAsync(CancellationToken cancellationToken = default)
    {
        var candidate = await GetMyCandidateOrThrowAsync(cancellationToken);
        return ToDto(candidate);
    }

    public async Task<CandidateProfileDto> UpdateMyProfileAsync(UpdateCandidateProfileRequest request, CancellationToken cancellationToken = default)
    {
        var candidate = await GetMyCandidateOrThrowAsync(cancellationToken);

        ApplyScalarFields(candidate, request);
        ApplyChildCollections(candidate, request);
        candidate.ResumeParseStatus = ResumeParseStatus.ManuallyReviewed;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToDto(candidate);
    }

    public async Task<CandidateProfileDto> UploadMyResumeAsync(Stream fileContent, string fileName, string contentType, CancellationToken cancellationToken = default)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        if (!AllowedResumeExtensions.Contains(extension))
        {
            throw new ValidationException([
                new ValidationFailure(nameof(fileName), "Only PDF and DOCX resumes are supported (legacy .doc files are not)."),
            ]);
        }

        using var buffered = new MemoryStream();
        await fileContent.CopyToAsync(buffered, cancellationToken);
        if (buffered.Length > MaxResumeSizeBytes)
        {
            throw new ValidationException([
                new ValidationFailure(nameof(fileName), "Resume files must be 5 MB or smaller."),
            ]);
        }

        var candidate = await GetMyCandidateOrThrowAsync(cancellationToken);

        buffered.Position = 0;
        var parseResult = await resumeParser.ParseAsync(buffered, fileName, contentType, cancellationToken);

        buffered.Position = 0;
        var storedPath = await fileStorageService.SaveAsync(buffered, fileName, ResumeContainer, cancellationToken);

        candidate.ResumeFileUrl = storedPath;
        candidate.ResumeFileName = fileName;
        candidate.ResumeUploadedAt = timeProvider.GetUtcNow().UtcDateTime;
        candidate.ResumeRawText = parseResult.RawText;
        candidate.ResumeParseStatus = ResumeParseStatus.Parsed;
        candidate.ResumeParsedAt = timeProvider.GetUtcNow().UtcDateTime;

        candidate.LinkedInUrl ??= parseResult.LinkedInUrl;
        candidate.PortfolioUrl ??= parseResult.PortfolioUrl;
        candidate.City ??= parseResult.City;
        candidate.Address ??= parseResult.Address;
        candidate.YearsOfExperience ??= parseResult.TotalYearsOfExperience;

        await ApplyParsedCollectionsAsync(candidate, parseResult, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToDto(candidate);
    }

    public async Task<(Stream Content, string FileName)> GetMyResumeStreamAsync(CancellationToken cancellationToken = default)
    {
        var candidate = await GetMyCandidateOrThrowAsync(cancellationToken);
        return await ReadResumeAsync(candidate, cancellationToken);
    }

    public async Task<PagedResult<CandidateListItemDto>> SearchAsync(CandidateSearchFilter filter, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var paged = await unitOfWork.Candidates.SearchPagedAsync(filter, pageNumber, pageSize, cancellationToken);
        return new PagedResult<CandidateListItemDto>
        {
            Items = paged.Items.Select(ToListItemDto).ToList(),
            PageNumber = paged.PageNumber,
            PageSize = paged.PageSize,
            TotalCount = paged.TotalCount,
        };
    }

    public async Task<CandidateProfileDto> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var candidate = await GetOrThrowAsync(id, cancellationToken);
        return ToDto(candidate);
    }

    public async Task<CandidateProfileDto> UpdateAsync(long id, UpdateCandidateProfileRequest request, CancellationToken cancellationToken = default)
    {
        var candidate = await GetOrThrowAsync(id, cancellationToken);

        ApplyScalarFields(candidate, request);
        ApplyChildCollections(candidate, request);
        // Deliberately not touching ResumeParseStatus — only the candidate's own save confirms
        // their own onboarding (see plan finding 6).

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ToDto(candidate);
    }

    public async Task<(Stream Content, string FileName)> GetResumeStreamAsync(long id, CancellationToken cancellationToken = default)
    {
        var candidate = await GetOrThrowAsync(id, cancellationToken);
        return await ReadResumeAsync(candidate, cancellationToken);
    }

    public async Task DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        var candidate = await GetOrThrowAsync(id, cancellationToken);

        if (await unitOfWork.Applications.AnyAsync(a => a.CandidateId == id, cancellationToken))
            throw new ConflictException("Cannot delete this candidate: they still have job applications.");

        unitOfWork.Candidates.Remove(candidate);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<(Stream Content, string FileName)> ReadResumeAsync(Candidate candidate, CancellationToken cancellationToken)
    {
        if (candidate.ResumeFileUrl is null || candidate.ResumeFileName is null)
            throw new NotFoundException(nameof(Candidate.ResumeFileUrl), candidate.Id);

        var stream = await fileStorageService.ReadAsync(candidate.ResumeFileUrl, cancellationToken);
        return (stream, candidate.ResumeFileName);
    }

    private async Task<Candidate> GetMyCandidateOrThrowAsync(CancellationToken cancellationToken)
    {
        var candidateId = currentUserService.CandidateId
            ?? throw new ForbiddenAccessException("This account has no candidate profile.");
        return await GetOrThrowAsync(candidateId, cancellationToken);
    }

    private async Task<Candidate> GetOrThrowAsync(long id, CancellationToken cancellationToken) =>
        await unitOfWork.Candidates.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Candidate), id);

    private static void ApplyScalarFields(Candidate candidate, UpdateCandidateProfileRequest request)
    {
        candidate.CountryId = request.CountryId;
        candidate.NationalityCountryId = request.NationalityCountryId;
        candidate.PhoneCountryCode = request.PhoneCountryCode;
        candidate.StateProvince = request.StateProvince;
        candidate.City = request.City;
        candidate.Address = request.Address;
        candidate.TimeZoneId = request.TimeZoneId;
        candidate.WorkAuthorizationStatus = request.WorkAuthorizationStatus;
        candidate.WorkAuthorizationDetails = request.WorkAuthorizationDetails;
        candidate.CurrentJobTitle = request.CurrentJobTitle;
        candidate.CurrentCompany = request.CurrentCompany;
        candidate.YearsOfExperience = request.YearsOfExperience;
        candidate.PreferredLocation = request.PreferredLocation;
        candidate.EmploymentPreference = request.EmploymentPreference;
        candidate.LinkedInUrl = request.LinkedInUrl;
        candidate.PortfolioUrl = request.PortfolioUrl;
        candidate.CurrentSalary = request.CurrentSalary;
        candidate.ExpectedSalary = request.ExpectedSalary;
        candidate.SalaryCurrency = request.SalaryCurrency;
        candidate.NoticePeriodDays = request.NoticePeriodDays;
        candidate.Summary = request.Summary;
    }

    private void ApplyChildCollections(Candidate candidate, UpdateCandidateProfileRequest request)
    {
        candidate.Education.Clear();
        foreach (var e in request.Education)
            candidate.Education.Add(new Education { InstitutionName = e.InstitutionName, Degree = e.Degree, FieldOfStudy = e.FieldOfStudy, StartDate = e.StartDate, EndDate = e.EndDate, GradeOrGpa = e.GradeOrGpa });

        candidate.Experience.Clear();
        foreach (var e in request.Experience)
            candidate.Experience.Add(new CandidateExperience { CompanyName = e.CompanyName, JobTitle = e.JobTitle, StartDate = e.StartDate, EndDate = e.EndDate, IsCurrent = e.IsCurrent, Description = e.Description, Location = e.Location });

        candidate.Certifications.Clear();
        foreach (var c in request.Certifications)
            candidate.Certifications.Add(new Certification { Name = c.Name, IssuingOrganization = c.IssuingOrganization, IssueDate = c.IssueDate, ExpiryDate = c.ExpiryDate, CredentialId = c.CredentialId, CredentialUrl = c.CredentialUrl });

        candidate.Languages.Clear();
        foreach (var l in request.Languages)
            candidate.Languages.Add(new CandidateLanguage { LanguageName = l.LanguageName, ProficiencyLevel = l.ProficiencyLevel });

        candidate.Projects.Clear();
        foreach (var p in request.Projects)
            candidate.Projects.Add(new CandidateProject { ProjectName = p.ProjectName, Description = p.Description, TechnologiesUsed = p.TechnologiesUsed, ProjectUrl = p.ProjectUrl, StartDate = p.StartDate, EndDate = p.EndDate });

        candidate.CandidateSkills.Clear();
        foreach (var s in request.Skills)
            candidate.CandidateSkills.Add(new CandidateSkill { SkillId = s.SkillId, ProficiencyLevel = s.ProficiencyLevel, YearsOfExperience = s.YearsOfExperience });
    }

    private async Task ApplyParsedCollectionsAsync(Candidate candidate, ResumeParseResult parseResult, CancellationToken cancellationToken)
    {
        if (parseResult.Education.Count > 0)
        {
            candidate.Education.Clear();
            foreach (var e in parseResult.Education)
            {
                if (e.InstitutionName is null && e.Degree is null) continue;
                candidate.Education.Add(new Education
                {
                    InstitutionName = e.InstitutionName ?? "Unknown institution",
                    Degree = e.Degree ?? "Unknown degree",
                    FieldOfStudy = e.FieldOfStudy ?? "Unspecified",
                    StartDate = DateOnly.FromDateTime(DateTime.UtcNow),
                });
            }
        }

        if (parseResult.Experience.Count > 0)
        {
            candidate.Experience.Clear();
            foreach (var e in parseResult.Experience)
            {
                if (e.CompanyName is null && e.JobTitle is null) continue;
                candidate.Experience.Add(new CandidateExperience
                {
                    CompanyName = e.CompanyName ?? "Unknown company",
                    JobTitle = e.JobTitle ?? "Unknown title",
                    StartDate = DateOnly.FromDateTime(DateTime.UtcNow),
                    IsCurrent = e.IsCurrent,
                });
            }
        }

        if (parseResult.Certifications.Count > 0)
        {
            candidate.Certifications.Clear();
            foreach (var c in parseResult.Certifications)
            {
                if (c.Name is null) continue;
                candidate.Certifications.Add(new Certification
                {
                    Name = c.Name,
                    IssuingOrganization = c.IssuingOrganization ?? "Unknown",
                    IssueDate = DateOnly.FromDateTime(DateTime.UtcNow),
                });
            }
        }

        if (parseResult.Projects.Count > 0)
        {
            candidate.Projects.Clear();
            foreach (var p in parseResult.Projects)
            {
                if (p.ProjectName is null) continue;
                candidate.Projects.Add(new CandidateProject { ProjectName = p.ProjectName, Description = p.Description });
            }
        }

        if (parseResult.Languages.Count > 0)
        {
            candidate.Languages.Clear();
            foreach (var languageName in parseResult.Languages)
                candidate.Languages.Add(new CandidateLanguage { LanguageName = languageName });
        }

        if (parseResult.Skills.Count > 0)
        {
            candidate.CandidateSkills.Clear();
            foreach (var skillName in parseResult.Skills)
            {
                var skill = await skillService.GetOrCreateAsync(skillName, cancellationToken);
                candidate.CandidateSkills.Add(new CandidateSkill { SkillId = skill.Id });
            }
        }
    }

    private static CandidateListItemDto ToListItemDto(Candidate c) => new(
        c.Id, c.User.FirstName, c.User.LastName, c.User.Email, c.CurrentJobTitle, c.YearsOfExperience, c.Country?.Name, c.Standing);

    private static CandidateProfileDto ToDto(Candidate c) => new(
        c.Id, c.User.FirstName, c.User.LastName, c.User.Email,
        c.CountryId, c.Country?.Name, c.NationalityCountryId, c.NationalityCountry?.Name,
        c.PhoneCountryCode, c.StateProvince, c.City, c.Address, c.TimeZoneId, c.TimeZone?.DisplayName,
        c.WorkAuthorizationStatus, c.WorkAuthorizationDetails, c.CurrentJobTitle, c.CurrentCompany, c.YearsOfExperience,
        c.PreferredLocation, c.EmploymentPreference, c.LinkedInUrl, c.PortfolioUrl,
        c.CurrentSalary, c.ExpectedSalary, c.SalaryCurrency, c.NoticePeriodDays,
        c.ResumeFileName, c.ResumeUploadedAt, c.ResumeParseStatus, c.Summary, c.Standing,
        c.Education.Select(e => new EducationDto(e.Id, e.InstitutionName, e.Degree, e.FieldOfStudy, e.StartDate, e.EndDate, e.GradeOrGpa)).ToList(),
        c.Experience.Select(e => new ExperienceDto(e.Id, e.CompanyName, e.JobTitle, e.StartDate, e.EndDate, e.IsCurrent, e.Description, e.Location)).ToList(),
        c.Certifications.Select(cert => new CertificationDto(cert.Id, cert.Name, cert.IssuingOrganization, cert.IssueDate, cert.ExpiryDate, cert.CredentialId, cert.CredentialUrl)).ToList(),
        c.Languages.Select(l => new CandidateLanguageDto(l.Id, l.LanguageName, l.ProficiencyLevel)).ToList(),
        c.Projects.Select(p => new CandidateProjectDto(p.Id, p.ProjectName, p.Description, p.TechnologiesUsed, p.ProjectUrl, p.StartDate, p.EndDate)).ToList(),
        c.CandidateSkills.Select(cs => new CandidateSkillDto(cs.SkillId, cs.Skill.Name, cs.ProficiencyLevel, cs.YearsOfExperience)).ToList());
}
