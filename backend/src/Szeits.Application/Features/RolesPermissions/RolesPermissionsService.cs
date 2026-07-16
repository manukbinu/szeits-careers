using Szeits.Application.Common.Interfaces;
using Szeits.Application.Features.RolesPermissions.DTOs;

namespace Szeits.Application.Features.RolesPermissions;

public class RolesPermissionsService(IUnitOfWork unitOfWork) : IRolesPermissionsService
{
    public async Task<RolesPermissionsMatrixDto> GetMatrixAsync(CancellationToken cancellationToken = default)
    {
        var roles = await unitOfWork.Roles.ListAsync(cancellationToken: cancellationToken);
        var permissions = await unitOfWork.Permissions.GetAllWithRolesAsync(cancellationToken);

        var roleDtos = roles.OrderBy(r => r.Name).Select(r => new RoleSummaryDto(r.Id, r.Name)).ToList();
        var permissionDtos = permissions
            .Select(p => new PermissionRowDto(p.Code, p.Description, p.Module, p.RolePermissions.Select(rp => rp.Role.Name).ToList()))
            .ToList();

        return new RolesPermissionsMatrixDto(roleDtos, permissionDtos);
    }
}
