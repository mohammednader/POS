using POS.Domain.Common;

namespace POS.Domain.Entities.Identity;

public class RefreshToken : BaseEntity
{
    public Guid UserId { get; private set; }
    public string Token { get; private set; } = string.Empty;
    public DateTime ExpiresAt { get; private set; }
    public DateTime IssuedAt { get; private set; }
    public string? IssuedToIp { get; private set; }
    public DateTime? RevokedAt { get; private set; }
    public string? RevokedByIp { get; private set; }
    public string? ReplacedByToken { get; private set; }

    public bool IsActive => RevokedAt is null && DateTime.UtcNow < ExpiresAt;

    private RefreshToken() { }

    public static RefreshToken Issue(Guid userId, string token, TimeSpan lifetime, string? ip = null)
        => new()
        {
            UserId = userId,
            Token = token,
            IssuedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.Add(lifetime),
            IssuedToIp = ip
        };

    public void Revoke(string? ip = null, string? replacedBy = null)
    {
        RevokedAt = DateTime.UtcNow;
        RevokedByIp = ip;
        ReplacedByToken = replacedBy;
    }
}
