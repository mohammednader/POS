using MediatR;
using POS.Application.Common.Exceptions;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Users.Commands.UpdateUser;

public class UpdateUserCommandHandler(
    IUserRepository users,
    IUnitOfWork uow) : IRequestHandler<UpdateUserCommand>
{
    public async Task Handle(UpdateUserCommand request, CancellationToken ct)
    {
        var user = await users.GetWithRolesAsync(request.Id, ct)
            ?? throw new NotFoundException($"User {request.Id} not found.");

        var emailKey = request.Email.Trim().ToLowerInvariant();
        if (emailKey != user.Email && await users.EmailExistsAsync(emailKey, ct))
            throw new ConflictException($"Email '{emailKey}' is already in use.");

        user.UpdateProfile(request.FullName, request.PhoneNumber, request.DefaultWarehouseId);
        if (emailKey != user.Email) user.UpdateEmail(emailKey);

        var existingRoleIds = user.UserRoles.Select(ur => ur.RoleId).ToHashSet();
        var requestedRoles = new List<Guid>();
        foreach (var roleName in request.Roles.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var role = await users.GetRoleByNameAsync(roleName, ct)
                ?? throw new NotFoundException($"Role '{roleName}' not found.");
            requestedRoles.Add(role.Id);
        }

        foreach (var roleId in existingRoleIds.Except(requestedRoles)) user.RemoveRole(roleId);
        foreach (var roleId in requestedRoles.Except(existingRoleIds)) user.AssignRole(roleId);

        await uow.SaveChangesAsync(ct);
    }
}
