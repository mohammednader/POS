using POS.Domain.Common;
using POS.Domain.Enums;

namespace POS.Domain.Entities.Audit;

public class AuditLog : BaseEntity
{
    public string EntityName { get; private set; } = string.Empty;
    public string EntityId { get; private set; } = string.Empty;
    public AuditAction Action { get; private set; }
    public string? OldValues { get; private set; }
    public string? NewValues { get; private set; }
    public string? ChangedColumns { get; private set; }
    public string? UserId { get; private set; }
    public string? UserName { get; private set; }
    public string? IpAddress { get; private set; }
    public DateTime Timestamp { get; private set; }

    private AuditLog() { }

    public static AuditLog Create(string entityName, string entityId, AuditAction action,
        string? oldValues, string? newValues, string? changedColumns,
        string? userId, string? userName, string? ipAddress)
        => new()
        {
            EntityName = entityName,
            EntityId = entityId,
            Action = action,
            OldValues = oldValues,
            NewValues = newValues,
            ChangedColumns = changedColumns,
            UserId = userId,
            UserName = userName,
            IpAddress = ipAddress,
            Timestamp = DateTime.UtcNow
        };
}
