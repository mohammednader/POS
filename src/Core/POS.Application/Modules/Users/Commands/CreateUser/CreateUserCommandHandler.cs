using MediatR;
using POS.Application.Common.Exceptions;
using POS.Domain.Entities.Identity;
using POS.Domain.Interfaces.Repositories;
using POS.Domain.Interfaces.Services;

namespace POS.Application.Modules.Users.Commands.CreateUser;

public class CreateUserCommandHandler(
    IUserRepository users,
    IPasswordHasher hasher,
    IUnitOfWork uow) : IRequestHandler<CreateUserCommand, Guid>
{
    public async Task<Guid> Handle(CreateUserCommand request, CancellationToken ct)
    {
        var username = request.Username.Trim().ToLowerInvariant();
        var email = request.Email.Trim().ToLowerInvariant();

        if (await users.UsernameExistsAsync(username, ct))
            throw new ConflictException($"Username '{username}' is already in use.");
        if (await users.EmailExistsAsync(email, ct))
            throw new ConflictException($"Email '{email}' is already in use.");

        var (hash, salt) = hasher.Hash(request.Password);
        var user = User.Create(username, email, request.FullName, hash, salt, request.DefaultWarehouseId);
        if (request.MustChangePassword)
            user.SetPassword(hash, salt, requireChange: true);

        foreach (var roleName in request.Roles.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var role = await users.GetRoleByNameAsync(roleName, ct)
                ?? throw new NotFoundException($"Role '{roleName}' not found.");
            user.AssignRole(role.Id);
        }

        await users.AddAsync(user, ct);
        await uow.SaveChangesAsync(ct);
        return user.Id;
    }
}
