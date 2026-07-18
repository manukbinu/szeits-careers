using Szeits.Application.Common.Exceptions;
using Szeits.Application.Common.Interfaces;
using Szeits.Application.Common.Models;
using Szeits.Application.Common.Utils;
using Szeits.Application.Features.Vacancies.DTOs;
using Szeits.Domain.Constants;
using Szeits.Domain.Entities;
using Szeits.Domain.Enums;

namespace Szeits.Application.Features.Vacancies;

public class VacancyService(IUnitOfWork unitOfWork, TimeProvider timeProvider) : IVacancyService
{
    public async Task<PagedResult<VacancyListItemDto>> GetAllAsync(VacancyFilter filter, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var paged = await unitOfWork.Vacancies.GetPagedAsync(filter, pageNumber, pageSize, cancellationToken);
        return Map(paged, ToListItemDto);
    }

    public async Task<VacancyDto> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var vacancy = await GetOrThrowAsync(id, cancellationToken);
        return ToDto(vacancy);
    }

    public async Task<VacancyDto> CreateAsync(CreateVacancyRequest request, CancellationToken cancellationToken = default)
    {
        await EnsureDepartmentExistsAsync(request.DepartmentId, cancellationToken);

        var vacancy = new Vacancy
        {
            Title = request.Title,
            Slug = await GenerateUniqueSlugAsync(request.Title, cancellationToken),
            DepartmentId = request.DepartmentId,
            Description = request.Description,
            Responsibilities = request.Responsibilities,
            Requirements = request.Requirements,
            EmploymentType = request.EmploymentType,
            WorkMode = request.WorkMode,
            MinExperienceYears = request.MinExperienceYears,
            MaxExperienceYears = request.MaxExperienceYears,
            Location = request.Location,
            CountryId = request.CountryId,
            MinSalary = request.MinSalary,
            MaxSalary = request.MaxSalary,
            SalaryCurrency = request.SalaryCurrency,
            OpeningsCount = request.OpeningsCount,
            ClosingDate = request.ClosingDate,
            Status = VacancyStatus.Draft,
        };

        ApplyRequiredSkills(vacancy, request.RequiredSkills);

        await unitOfWork.Vacancies.AddAsync(vacancy, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(vacancy.Id, cancellationToken);
    }

    public async Task<VacancyDto> UpdateAsync(long id, UpdateVacancyRequest request, CancellationToken cancellationToken = default)
    {
        await EnsureDepartmentExistsAsync(request.DepartmentId, cancellationToken);
        var vacancy = await GetOrThrowAsync(id, cancellationToken);

        vacancy.Title = request.Title;
        vacancy.DepartmentId = request.DepartmentId;
        vacancy.Description = request.Description;
        vacancy.Responsibilities = request.Responsibilities;
        vacancy.Requirements = request.Requirements;
        vacancy.EmploymentType = request.EmploymentType;
        vacancy.WorkMode = request.WorkMode;
        vacancy.MinExperienceYears = request.MinExperienceYears;
        vacancy.MaxExperienceYears = request.MaxExperienceYears;
        vacancy.Location = request.Location;
        vacancy.CountryId = request.CountryId;
        vacancy.MinSalary = request.MinSalary;
        vacancy.MaxSalary = request.MaxSalary;
        vacancy.SalaryCurrency = request.SalaryCurrency;
        vacancy.OpeningsCount = request.OpeningsCount;
        vacancy.ClosingDate = request.ClosingDate;

        vacancy.RequiredSkills.Clear();
        ApplyRequiredSkills(vacancy, request.RequiredSkills);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(vacancy);
    }

    public Task<VacancyDto> PublishAsync(long id, CancellationToken cancellationToken = default) =>
        TransitionAsync(id, VacancyStatus.Published, vacancy => vacancy.PostedAt = timeProvider.GetUtcNow().UtcDateTime, cancellationToken);

    public Task<VacancyDto> CloseAsync(long id, CancellationToken cancellationToken = default) =>
        TransitionAsync(id, VacancyStatus.Closed, vacancy => { }, cancellationToken);

    public Task<VacancyDto> ArchiveAsync(long id, CancellationToken cancellationToken = default) =>
        TransitionAsync(id, VacancyStatus.Archived, vacancy => { }, cancellationToken);

    public async Task<PagedResult<PublicVacancyListItemDto>> GetPublishedAsync(PublicVacancyFilter filter, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var paged = await unitOfWork.Vacancies.GetPublishedPagedAsync(filter, pageNumber, pageSize, cancellationToken);
        return Map(paged, ToPublicListItemDto);
    }

    public async Task<PublicVacancyDetailDto> GetPublishedBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        var vacancy = await unitOfWork.Vacancies.GetPublishedBySlugWithDetailsAsync(slug, cancellationToken)
            ?? throw new NotFoundException(nameof(Vacancy), slug);

        return ToPublicDetailDto(vacancy);
    }

    public async Task<IReadOnlyList<PublicDepartmentDto>> GetPublicDepartmentsAsync(CancellationToken cancellationToken = default)
    {
        var departments = await unitOfWork.Departments.ListAsync(d => d.IsActive, cancellationToken: cancellationToken);
        return departments.OrderBy(d => d.Name).Select(d => new PublicDepartmentDto(d.Id, d.Name)).ToList();
    }

    private async Task<VacancyDto> TransitionAsync(long id, VacancyStatus newStatus, Action<Vacancy> onTransition, CancellationToken cancellationToken)
    {
        var vacancy = await GetOrThrowAsync(id, cancellationToken);

        if (!VacancyStatusTransitions.Legal[vacancy.Status].Contains(newStatus))
            throw new ConflictException($"Cannot move a vacancy from '{vacancy.Status}' to '{newStatus}'.");

        vacancy.Status = newStatus;
        onTransition(vacancy);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(vacancy);
    }

    public async Task DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        var vacancy = await GetOrThrowAsync(id, cancellationToken);

        if (await unitOfWork.Applications.AnyAsync(a => a.VacancyId == id, cancellationToken))
            throw new ConflictException("Cannot delete this vacancy: it still has job applications.");

        unitOfWork.Vacancies.Remove(vacancy);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureDepartmentExistsAsync(long departmentId, CancellationToken cancellationToken)
    {
        if (!await unitOfWork.Departments.AnyAsync(d => d.Id == departmentId, cancellationToken))
            throw new NotFoundException(nameof(Department), departmentId);
    }

    private async Task<Vacancy> GetOrThrowAsync(long id, CancellationToken cancellationToken) =>
        await unitOfWork.Vacancies.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Vacancy), id);

    private async Task<string> GenerateUniqueSlugAsync(string title, CancellationToken cancellationToken)
    {
        var baseSlug = SlugGenerator.Slugify(title);
        var candidate = baseSlug;
        var suffix = 2;

        while (await unitOfWork.Vacancies.AnyAsync(v => v.Slug == candidate, cancellationToken))
        {
            candidate = $"{baseSlug}-{suffix}";
            suffix++;
        }

        return candidate;
    }

    private static void ApplyRequiredSkills(Vacancy vacancy, IReadOnlyList<VacancySkillRequest> requiredSkills)
    {
        foreach (var skill in requiredSkills)
            vacancy.RequiredSkills.Add(new VacancyRequiredSkill { SkillId = skill.SkillId, IsRequired = skill.IsRequired });
    }

    private static PagedResult<TDto> Map<TDto>(PagedResult<Vacancy> source, Func<Vacancy, TDto> map) => new()
    {
        Items = source.Items.Select(map).ToList(),
        PageNumber = source.PageNumber,
        PageSize = source.PageSize,
        TotalCount = source.TotalCount,
    };

    private static VacancyDto ToDto(Vacancy v) => new(
        v.Id, v.Title, v.Slug, v.DepartmentId, v.Department.Name, v.Description, v.Responsibilities, v.Requirements,
        v.EmploymentType, v.WorkMode, v.MinExperienceYears, v.MaxExperienceYears, v.Location, v.CountryId, v.Country?.Name,
        v.MinSalary, v.MaxSalary, v.SalaryCurrency, v.OpeningsCount, v.Status, v.PostedAt, v.ClosingDate,
        v.RequiredSkills.Select(rs => new VacancySkillDto(rs.SkillId, rs.Skill.Name, rs.IsRequired)).ToList(),
        v.Applications.Count);

    private static VacancyListItemDto ToListItemDto(Vacancy v) => new(
        v.Id, v.Title, v.Slug, v.Department.Name, v.EmploymentType, v.WorkMode, v.Status, v.OpeningsCount, v.PostedAt);

    private static PublicVacancyListItemDto ToPublicListItemDto(Vacancy v) => new(
        v.Slug, v.Title, v.Department.Name, v.EmploymentType, v.WorkMode, v.Location, v.PostedAt);

    private static PublicVacancyDetailDto ToPublicDetailDto(Vacancy v) => new(
        v.Slug, v.Title, v.Department.Name, v.Description, v.Responsibilities, v.Requirements, v.EmploymentType, v.WorkMode,
        v.MinExperienceYears, v.MaxExperienceYears, v.Location, v.Country?.Name, v.MinSalary, v.MaxSalary, v.SalaryCurrency,
        v.ClosingDate, v.RequiredSkills.Select(rs => new VacancySkillDto(rs.SkillId, rs.Skill.Name, rs.IsRequired)).ToList());
}
