namespace POS.Application.Modules.Roles.Dtos;

public record RoleListItemDto(
    Guid Id,
    string Name,
    string? Description,
    bool IsSystemRole,
    int PermissionCount,
    int UserCount);

public record RoleDetailsDto(
    Guid Id,
    string Name,
    string? Description,
    bool IsSystemRole,
    IReadOnlyList<string> Permissions);

public record PermissionGroupDto(string Group, IReadOnlyList<string> Permissions);
