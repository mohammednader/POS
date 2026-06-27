namespace POS.Application.Modules.Auth.Dtos;

public record AuthResultDto(
    Guid UserId,
    string Username,
    string Email,
    string FullName,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Permissions,
    string AccessToken,
    DateTime AccessTokenExpiresAt,
    string RefreshToken,
    bool MustChangePassword);

public record CurrentUserDto(
    Guid UserId,
    string Username,
    string Email,
    string FullName,
    Guid? DefaultWarehouseId,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Permissions);
