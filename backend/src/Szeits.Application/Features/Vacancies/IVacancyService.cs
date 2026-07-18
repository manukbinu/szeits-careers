using Szeits.Application.Common.Models;
using Szeits.Application.Features.Vacancies.DTOs;

namespace Szeits.Application.Features.Vacancies;

public interface IVacancyService
{
    Task<PagedResult<VacancyListItemDto>> GetAllAsync(VacancyFilter filter, int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<VacancyDto> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    Task<VacancyDto> CreateAsync(CreateVacancyRequest request, CancellationToken cancellationToken = default);

    Task<VacancyDto> UpdateAsync(long id, UpdateVacancyRequest request, CancellationToken cancellationToken = default);

    Task<VacancyDto> PublishAsync(long id, CancellationToken cancellationToken = default);

    Task<VacancyDto> CloseAsync(long id, CancellationToken cancellationToken = default);

    Task<VacancyDto> ArchiveAsync(long id, CancellationToken cancellationToken = default);

    Task DeleteAsync(long id, CancellationToken cancellationToken = default);

    Task<PagedResult<PublicVacancyListItemDto>> GetPublishedAsync(PublicVacancyFilter filter, int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<PublicVacancyDetailDto> GetPublishedBySlugAsync(string slug, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PublicDepartmentDto>> GetPublicDepartmentsAsync(CancellationToken cancellationToken = default);
}
