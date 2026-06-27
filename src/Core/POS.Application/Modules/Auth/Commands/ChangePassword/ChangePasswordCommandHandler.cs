using MediatR;
using POS.Application.Common.Exceptions;
using POS.Domain.Interfaces.Repositories;
using POS.Domain.Interfaces.Services;

namespace POS.Application.Modules.Auth.Commands.ChangePassword;

public class ChangePasswordCommandHandler(
    IUserRepository users,
    IPasswordHasher hasher,
    IUnitOfWork uow) : IRequestHandler<ChangePasswordCommand, Unit>
{
    public async Task<Unit> Handle(ChangePasswordCommand request, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(request.UserId, ct)
            ?? throw new NotFoundException("User not found.");

        if (!hasher.Verify(request.CurrentPassword, user.PasswordHash, user.PasswordSalt))
            throw new AuthenticationException("Current password is incorrect.");

        var (hash, salt) = hasher.Hash(request.NewPassword);
        user.SetPassword(hash, salt);
        await uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
