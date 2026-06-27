using POS.Domain.Common;

namespace POS.Domain.Entities.Identity;

public class User : AuditableEntity
{
    public string Username { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string FullName { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string PasswordSalt { get; private set; } = string.Empty;
    public string? PhoneNumber { get; private set; }
    public Guid? DefaultWarehouseId { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool MustChangePassword { get; private set; }
    public DateTime? LastLoginAt { get; private set; }
    public int FailedLoginAttempts { get; private set; }
    public DateTime? LockedOutUntil { get; private set; }

    private readonly List<UserRole> _userRoles = new();
    public IReadOnlyList<UserRole> UserRoles => _userRoles.AsReadOnly();

    private User() { }

    public static User Create(string username, string email, string fullName,
        string passwordHash, string passwordSalt, Guid? defaultWarehouseId = null)
        => new()
        {
            Username = username.Trim().ToLowerInvariant(),
            Email = email.Trim().ToLowerInvariant(),
            FullName = fullName,
            PasswordHash = passwordHash,
            PasswordSalt = passwordSalt,
            DefaultWarehouseId = defaultWarehouseId,
            CreatedAt = DateTime.UtcNow
        };

    public void AssignRole(Guid roleId)
    {
        if (_userRoles.Any(r => r.RoleId == roleId)) return;
        _userRoles.Add(UserRole.Create(Id, roleId));
        UpdatedAt = DateTime.UtcNow;
    }

    public void RemoveRole(Guid roleId)
    {
        var existing = _userRoles.FirstOrDefault(r => r.RoleId == roleId);
        if (existing != null)
        {
            _userRoles.Remove(existing);
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public void SetPassword(string passwordHash, string passwordSalt, bool requireChange = false)
    {
        PasswordHash = passwordHash;
        PasswordSalt = passwordSalt;
        MustChangePassword = requireChange;
        UpdatedAt = DateTime.UtcNow;
    }

    public void RecordSuccessfulLogin()
    {
        LastLoginAt = DateTime.UtcNow;
        FailedLoginAttempts = 0;
        LockedOutUntil = null;
        UpdatedAt = DateTime.UtcNow;
    }

    public void RecordFailedLogin(int lockoutThreshold = 5, int lockoutMinutes = 15)
    {
        FailedLoginAttempts++;
        if (FailedLoginAttempts >= lockoutThreshold)
            LockedOutUntil = DateTime.UtcNow.AddMinutes(lockoutMinutes);
        UpdatedAt = DateTime.UtcNow;
    }

    public bool IsLockedOut() => LockedOutUntil.HasValue && LockedOutUntil > DateTime.UtcNow;

    public void Deactivate() { IsActive = false; UpdatedAt = DateTime.UtcNow; }
    public void Activate() { IsActive = true; UpdatedAt = DateTime.UtcNow; }

    public void UpdateProfile(string fullName, string? phoneNumber, Guid? defaultWarehouseId)
    {
        FullName = fullName;
        PhoneNumber = phoneNumber;
        DefaultWarehouseId = defaultWarehouseId;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateEmail(string email)
    {
        Email = email.Trim().ToLowerInvariant();
        UpdatedAt = DateTime.UtcNow;
    }
}
