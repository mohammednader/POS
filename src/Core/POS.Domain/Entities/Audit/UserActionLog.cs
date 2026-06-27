using POS.Domain.Common;
using POS.Domain.Enums;

namespace POS.Domain.Entities.Audit;

public class UserActionLog : BaseEntity
{
    public UserActionType ActionType { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public string? UserId { get; private set; }
    public string? UserName { get; private set; }
    public string? ReferenceType { get; private set; }
    public Guid? ReferenceId { get; private set; }
    public string? Metadata { get; private set; }
    public string? IpAddress { get; private set; }
    public string? UserAgent { get; private set; }
    public bool IsSuccessful { get; private set; } = true;
    public DateTime PerformedAt { get; private set; }

    private UserActionLog() { }

    public static UserActionLog Create(UserActionType type, string description,
        string? userId = null, string? userName = null,
        string? referenceType = null, Guid? referenceId = null,
        string? metadata = null, string? ipAddress = null, string? userAgent = null,
        bool isSuccessful = true)
        => new()
        {
            ActionType = type,
            Description = description,
            UserId = userId,
            UserName = userName,
            ReferenceType = referenceType,
            ReferenceId = referenceId,
            Metadata = metadata,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            IsSuccessful = isSuccessful,
            PerformedAt = DateTime.UtcNow
        };
}
