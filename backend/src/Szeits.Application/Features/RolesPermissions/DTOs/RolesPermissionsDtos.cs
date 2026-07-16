namespace Szeits.Application.Features.RolesPermissions.DTOs;

public record RoleSummaryDto(long Id, string Name);

public record PermissionRowDto(string Code, string? Description, string? Module, IReadOnlyList<string> GrantedToRoleNames);

public record RolesPermissionsMatrixDto(IReadOnlyList<RoleSummaryDto> Roles, IReadOnlyList<PermissionRowDto> Permissions);
