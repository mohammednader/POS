using MediatR;
using POS.Application.Common.Exceptions;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Users.Commands.SetUserActive;

public record SetUserActiveCommand(Guid Id, bool IsActive) : IRequest;

public class SetUserActiveCommandHandler(IUserRepository users, IUnitOfWork uow)
    : IRequestHandler<SetUserActiveCommand>
{
    public async Task Handle(SetUserActiveCommand request, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(request.Id, ct)
            ?? throw new NotFoundException($"User {request.Id} not found.");
        if (request.IsActive) user.Activate(); else user.Deactivate();
        await uow.SaveChangesAsync(ct);
    }
}
