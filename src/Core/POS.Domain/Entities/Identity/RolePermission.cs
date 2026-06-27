using POS.Domain.Common;

namespace POS.Domain.Entities.Identity;

public class RolePermission : BaseEntity
{
    public Guid RoleId { get; private set; }
    public string PermissionCode { get; private set; } = string.Empty;

    private RolePermission() { }

    internal static RolePermission Create(Guid roleId, string permissionCode)
        => new() { RoleId = roleId, PermissionCode = permissionCode };
}
