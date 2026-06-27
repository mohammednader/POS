using MediatR;
using POS.Application.Modules.Roles.Dtos;
using POS.Domain.Common;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Roles.Queries.GetRoles;

public class GetRolesQueryHandler(IRoleRepository roles)
    : IRequestHandler<GetRolesQuery, IReadOnlyList<RoleListItemDto>>
{
    public async Task<IReadOnlyList<RoleListItemDto>> Handle(GetRolesQuery request, CancellationToken ct)
    {
        var list = await roles.ListWithPermissionsAsync(ct);
        var result = new List<RoleListItemDto>();
        foreach (var role in list)
        {
            var userCount = await roles.CountUsersInRoleAsync(role.Id, ct);
            result.Add(new RoleListItemDto(role.Id, role.Name, role.Description, role.IsSystemRole, role.Permissions.Count, userCount));
        }
        return result;
    }
}

public class GetRoleByIdQueryHandler(IRoleRepository roles)
    : IRequestHandler<GetRoleByIdQuery, RoleDetailsDto?>
{
    public async Task<RoleDetailsDto?> Handle(GetRoleByIdQuery request, CancellationToken ct)
    {
        var role = await roles.GetWithPermissionsAsync(request.Id, ct);
        return role is null ? null : new RoleDetailsDto(
            role.Id, role.Name, role.Description, role.IsSystemRole,
            role.Permissions.Select(p => p.PermissionCode).OrderBy(p => p).ToList());
    }
}

public class GetPermissionsQueryHandler
    : IRequestHandler<GetPermissionsQuery, IReadOnlyList<PermissionGroupDto>>
{
    public Task<IReadOnlyList<PermissionGroupDto>> Handle(GetPermissionsQuery request, CancellationToken ct)
    {
        var groups = Permissions.All
            .GroupBy(p => p.Split('.')[0])
            .Select(g => new PermissionGroupDto(g.Key, g.OrderBy(p => p).ToList()))
            .OrderBy(g => g.Group)
            .ToList();
        return Task.FromResult<IReadOnlyList<PermissionGroupDto>>(groups);
    }
}
