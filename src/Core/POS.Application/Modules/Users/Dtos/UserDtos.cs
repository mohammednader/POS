namespace POS.Application.Modules.Users.Dtos;

public record UserListItemDto(
    Guid Id,
    string Username,
    string Email,
    string FullName,
    string? PhoneNumber,
    bool IsActive,
    DateTime? LastLoginAt,
    IReadOnlyList<string> Roles,
    DateTime CreatedAt);

public record UserDetailsDto(
    Guid Id,
    string Username,
    string Email,
    string FullName,
    string? PhoneNumber,
    Guid? DefaultWarehouseId,
    bool IsActive,
    bool MustChangePassword,
    DateTime? LastLoginAt,
    int FailedLoginAttempts,
    DateTime? LockedOutUntil,
    IReadOnlyList<string> Roles,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
