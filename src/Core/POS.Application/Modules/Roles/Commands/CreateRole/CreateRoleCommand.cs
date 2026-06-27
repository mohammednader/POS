using MediatR;
using POS.Application.Common.Exceptions;
using POS.Domain.Common;
using POS.Domain.Entities.Identity;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Roles.Commands.CreateRole;

public record CreateRoleCommand(string Name, string? Description, IReadOnlyList<string> Permissions) : IRequest<Guid>;

public class CreateRoleCommandHandler(IRoleRepository roles, IUnitOfWork uow)
    : IRequestHandler<CreateRoleCommand, Guid>
{
    public async Task<Guid> Handle(CreateRoleCommand request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ValidationException(new Dictionary<string, string[]> { ["Name"] = ["Name is required."] });
        if (await roles.NameExistsAsync(request.Name, ct: ct))
            throw new ConflictException($"Role '{request.Name}' already exists.");

        var role = Role.Create(request.Name.Trim(), request.Description);
        var validPerms = Permissions.All.ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var p in request.Permissions.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (!validPerms.Contains(p))
                throw new ValidationException(new Dictionary<string, string[]> { ["Permissions"] = [$"Unknown permission '{p}'."] });
            role.GrantPermission(p);
        }

        await roles.AddAsync(role, ct);
        await uow.SaveChangesAsync(ct);
        return role.Id;
    }
}
