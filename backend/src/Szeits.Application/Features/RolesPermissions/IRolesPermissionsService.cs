using Szeits.Application.Features.RolesPermissions.DTOs;

namespace Szeits.Application.Features.RolesPermissions;

public interface IRolesPermissionsService
{
    Task<RolesPermissionsMatrixDto> GetMatrixAsync(CancellationToken cancellationToken = default);
}
