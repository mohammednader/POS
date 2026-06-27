using POS.Domain.Common;

namespace POS.Domain.Entities.Identity;

public class Role : AuditableEntity
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public bool IsSystemRole { get; private set; }

    private readonly List<RolePermission> _permissions = new();
    public IReadOnlyList<RolePermission> Permissions => _permissions.AsReadOnly();

    private Role() { }

    public static Role Create(string name, string? description = null, bool isSystem = false)
        => new()
        {
            Name = name,
            Description = description,
            IsSystemRole = isSystem,
            CreatedAt = DateTime.UtcNow
        };

    public void GrantPermission(string permissionCode)
    {
        if (_permissions.Any(p => p.PermissionCode == permissionCode)) return;
        _permissions.Add(RolePermission.Create(Id, permissionCode));
        UpdatedAt = DateTime.UtcNow;
    }

    public void RevokePermission(string permissionCode)
    {
        var existing = _permissions.FirstOrDefault(p => p.PermissionCode == permissionCode);
        if (existing != null)
        {
            _permissions.Remove(existing);
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public void Update(string name, string? description)
    {
        Name = name;
        Description = description;
        UpdatedAt = DateTime.UtcNow;
    }
}
