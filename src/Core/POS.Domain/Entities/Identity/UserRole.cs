using POS.Domain.Common;

namespace POS.Domain.Entities.Identity;

public class UserRole : BaseEntity
{
    public Guid UserId { get; private set; }
    public Guid RoleId { get; private set; }
    public DateTime AssignedAt { get; private set; }

    private UserRole() { }

    internal static UserRole Create(Guid userId, Guid roleId)
        => new() { UserId = userId, RoleId = roleId, AssignedAt = DateTime.UtcNow };
}
