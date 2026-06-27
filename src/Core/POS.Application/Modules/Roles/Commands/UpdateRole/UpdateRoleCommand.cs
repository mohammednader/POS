using MediatR;
using POS.Application.Common.Exceptions;
using POS.Domain.Common;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Roles.Commands.UpdateRole;

public record UpdateRoleCommand(Guid Id, string Name, string? Description, IReadOnlyList<string> Permissions) : IRequest;

public class UpdateRoleCommandHandler(IRoleRepository roles, IUnitOfWork uow)
    : IRequestHandler<UpdateRoleCommand>
{
    public async Task Handle(UpdateRoleCommand request, CancellationToken ct)
    {
        var role = await roles.GetWithPermissionsAsync(request.Id, ct)
            ?? throw new NotFoundException($"Role {request.Id} not found.");

        if (role.Name != request.Name && await roles.NameExistsAsync(request.Name, role.Id, ct))
            throw new ConflictException($"Role '{request.Name}' already exists.");

        if (!role.IsSystemRole)
            role.Update(request.Name.Trim(), request.Description);

        var validPerms = Permissions.All.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var requested = request.Permissions.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        foreach (var p in requested)
            if (!validPerms.Contains(p))
                throw new ValidationException(new Dictionary<string, string[]> { ["Permissions"] = [$"Unknown permission '{p}'."] });

        var current = role.Permissions.Select(rp => rp.PermissionCode).ToList();
        foreach (var revoked in current.Except(requested, StringComparer.OrdinalIgnoreCase))
            role.RevokePermission(revoked);
        foreach (var granted in requested.Except(current, StringComparer.OrdinalIgnoreCase))
            role.GrantPermission(granted);

        await uow.SaveChangesAsync(ct);
    }
}
