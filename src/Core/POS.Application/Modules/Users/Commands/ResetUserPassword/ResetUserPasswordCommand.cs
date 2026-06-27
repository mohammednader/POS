using MediatR;
using POS.Application.Common.Exceptions;
using POS.Domain.Interfaces.Repositories;
using POS.Domain.Interfaces.Services;

namespace POS.Application.Modules.Users.Commands.ResetUserPassword;

public record ResetUserPasswordCommand(Guid Id, string NewPassword, bool MustChangePassword = true) : IRequest;

public class ResetUserPasswordCommandHandler(
    IUserRepository users,
    IPasswordHasher hasher,
    IUnitOfWork uow) : IRequestHandler<ResetUserPasswordCommand>
{
    public async Task Handle(ResetUserPasswordCommand request, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(request.Id, ct)
            ?? throw new NotFoundException($"User {request.Id} not found.");
        var (hash, salt) = hasher.Hash(request.NewPassword);
        user.SetPassword(hash, salt, request.MustChangePassword);
        await uow.SaveChangesAsync(ct);
    }
}
