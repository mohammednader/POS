using MediatR;
using POS.Application.Modules.Auth.Dtos;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Auth.Queries.GetCurrentUser;

public class GetCurrentUserQueryHandler(IUserRepository users)
    : IRequestHandler<GetCurrentUserQuery, CurrentUserDto?>
{
    public async Task<CurrentUserDto?> Handle(GetCurrentUserQuery request, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(request.UserId, ct);
        if (user is null) return null;
        var (roles, permissions) = await users.GetRolesAndPermissionsAsync(user.Id, ct);
        return new CurrentUserDto(user.Id, user.Username, user.Email, user.FullName,
            user.DefaultWarehouseId, roles, permissions);
    }
}
