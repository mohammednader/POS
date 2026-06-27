using MediatR;
using POS.Application.Modules.Roles.Dtos;

namespace POS.Application.Modules.Roles.Queries.GetRoles;

public record GetRolesQuery() : IRequest<IReadOnlyList<RoleListItemDto>>;

public record GetRoleByIdQuery(Guid Id) : IRequest<RoleDetailsDto?>;

public record GetPermissionsQuery() : IRequest<IReadOnlyList<PermissionGroupDto>>;
