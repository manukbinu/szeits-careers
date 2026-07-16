using Szeits.Application.Common.Models;
using Szeits.Application.Features.Applications.DTOs;

namespace Szeits.Application.Features.Applications;

public interface IJobApplicationService
{
    Task<ApplicationDto> ApplyAsync(CreateApplicationRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ApplicationListItemDto>> GetMyApplicationsAsync(CancellationToken cancellationToken = default);

    Task WithdrawMyApplicationAsync(long id, WithdrawApplicationRequest request, CancellationToken cancellationToken = default);

    Task<PagedResult<ApplicationListItemDto>> GetPipelineAsync(long? vacancyId, Szeits.Domain.Enums.ApplicationStatus? status, int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<ApplicationDto> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    Task<ApplicationDto> UpdateStatusAsync(long id, UpdateApplicationStatusRequest request, CancellationToken cancellationToken = default);
}
