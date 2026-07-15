using Szeits.Domain.Common;

namespace Szeits.Domain.Entities;

public class Permission : BaseEntity
{
    public string Code { get; set; } = null!;
    public string? Description { get; set; }
    public string? Module { get; set; }

    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}
