using MediatR;
using POS.Application.Modules.Users.Dtos;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Users.Queries.GetUsers;

public class GetUsersQueryHandler(IUserRepository users)
    : IRequestHandler<GetUsersQuery, IReadOnlyList<UserListItemDto>>
{
    public async Task<IReadOnlyList<UserListItemDto>> Handle(GetUsersQuery request, CancellationToken ct)
    {
        var list = await users.ListWithRolesAsync(request.Search, ct);
        return list.Select(t => new UserListItemDto(
            t.User.Id, t.User.Username, t.User.Email, t.User.FullName,
            t.User.PhoneNumber, t.User.IsActive, t.User.LastLoginAt,
            t.Roles, t.User.CreatedAt)).ToList();
    }
}

public class GetUserByIdQueryHandler(IUserRepository users)
    : IRequestHandler<GetUserByIdQuery, UserDetailsDto?>
{
    public async Task<UserDetailsDto?> Handle(GetUserByIdQuery request, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(request.Id, ct);
        if (user is null) return null;
        var roles = await users.GetRoleNamesAsync(user.Id, ct);
        return new UserDetailsDto(
            user.Id, user.Username, user.Email, user.FullName, user.PhoneNumber,
            user.DefaultWarehouseId, user.IsActive, user.MustChangePassword,
            user.LastLoginAt, user.FailedLoginAttempts, user.LockedOutUntil,
            roles, user.CreatedAt, user.UpdatedAt);
    }
}
