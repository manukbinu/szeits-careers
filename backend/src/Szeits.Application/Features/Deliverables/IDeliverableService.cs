using Szeits.Application.Features.Deliverables.DTOs;

namespace Szeits.Application.Features.Deliverables;

public interface IDeliverableService
{
    Task<DeliverableDto> SubmitAsync(long taskItemId, Stream fileContent, string fileName, string contentType, string? description, CancellationToken cancellationToken = default);

    Task<DeliverableDto> ReviewAsync(long deliverableId, ReviewDeliverableRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DeliverableDto>> GetForTaskAsync(long taskItemId, CancellationToken cancellationToken = default);

    Task<(Stream Content, string FileName, string ContentType)> DownloadAsync(long deliverableId, CancellationToken cancellationToken = default);
}
