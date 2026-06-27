using MediatR;
using POS.Application.Common.Exceptions;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Users.Commands.DeleteUser;

public record DeleteUserCommand(Guid Id) : IRequest;

public class DeleteUserCommandHandler(IUserRepository users, IUnitOfWork uow)
    : IRequestHandler<DeleteUserCommand>
{
    public async Task Handle(DeleteUserCommand request, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(request.Id, ct)
            ?? throw new NotFoundException($"User {request.Id} not found.");
        await users.DeleteAsync(user, ct);
        await uow.SaveChangesAsync(ct);
    }
}
