using MediatR;
using POS.Application.Common.Exceptions;
using POS.Application.Modules.Auth.Dtos;
using POS.Domain.Interfaces.Repositories;
using POS.Domain.Interfaces.Services;
using DomainRefreshToken = POS.Domain.Entities.Identity.RefreshToken;

namespace POS.Application.Modules.Auth.Commands.Login;

public class LoginCommandHandler(
    IUserRepository users,
    IPasswordHasher hasher,
    IJwtTokenService jwt,
    IUnitOfWork uow) : IRequestHandler<LoginCommand, AuthResultDto>
{
    private static readonly TimeSpan RefreshTokenLifetime = TimeSpan.FromDays(14);

    public async Task<AuthResultDto> Handle(LoginCommand request, CancellationToken ct)
    {
        var user = await users.GetByUsernameOrEmailAsync(request.UsernameOrEmail.Trim(), ct)
            ?? throw new AuthenticationException("Invalid credentials.");

        if (!user.IsActive)
            throw new AuthenticationException("Account is deactivated.");

        if (user.IsLockedOut())
            throw new AuthenticationException("Account is temporarily locked. Try again later.");

        if (!hasher.Verify(request.Password, user.PasswordHash, user.PasswordSalt))
        {
            user.RecordFailedLogin();
            await uow.SaveChangesAsync(ct);
            throw new AuthenticationException("Invalid credentials.");
        }

        user.RecordSuccessfulLogin();

        var (roles, permissions) = await users.GetRolesAndPermissionsAsync(user.Id, ct);
        var accessToken = jwt.GenerateAccessToken(user, roles, permissions, out var expiresAt);
        var refreshTokenValue = jwt.GenerateRefreshToken();
        var refreshToken = DomainRefreshToken.Issue(user.Id, refreshTokenValue, RefreshTokenLifetime, request.IpAddress);
        await users.AddRefreshTokenAsync(refreshToken, ct);
        await uow.SaveChangesAsync(ct);

        return new AuthResultDto(
            user.Id, user.Username, user.Email, user.FullName,
            roles, permissions, accessToken, expiresAt, refreshTokenValue, user.MustChangePassword);
    }
}
