using MediatR;
using POS.Application.Common.Exceptions;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Roles.Commands.DeleteRole;

public record DeleteRoleCommand(Guid Id) : IRequest;

public class DeleteRoleCommandHandler(IRoleRepository roles, IUnitOfWork uow)
    : IRequestHandler<DeleteRoleCommand>
{
    public async Task Handle(DeleteRoleCommand request, CancellationToken ct)
    {
        var role = await roles.GetByIdAsync(request.Id, ct)
            ?? throw new NotFoundException($"Role {request.Id} not found.");
        if (role.IsSystemRole)
            throw new ConflictException($"System role '{role.Name}' cannot be deleted.");
        if (await roles.CountUsersInRoleAsync(role.Id, ct) > 0)
            throw new ConflictException($"Role '{role.Name}' is assigned to users; remove assignments first.");

        await roles.DeleteAsync(role, ct);
        await uow.SaveChangesAsync(ct);
    }
}
