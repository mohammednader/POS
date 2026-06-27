using MediatR;
using POS.Application.Common.Exceptions;
using POS.Application.Modules.Auth.Dtos;
using POS.Domain.Interfaces.Repositories;
using POS.Domain.Interfaces.Services;
using DomainRefreshToken = POS.Domain.Entities.Identity.RefreshToken;

namespace POS.Application.Modules.Auth.Commands.RefreshToken;

public class RefreshTokenCommandHandler(
    IUserRepository users,
    IJwtTokenService jwt,
    IUnitOfWork uow) : IRequestHandler<RefreshTokenCommand, AuthResultDto>
{
    private static readonly TimeSpan RefreshTokenLifetime = TimeSpan.FromDays(14);

    public async Task<AuthResultDto> Handle(RefreshTokenCommand request, CancellationToken ct)
    {
        var existing = await users.GetRefreshTokenAsync(request.RefreshToken, ct)
            ?? throw new AuthenticationException("Invalid refresh token.");

        if (!existing.IsActive)
            throw new AuthenticationException("Refresh token is no longer valid.");

        var user = await users.GetByIdAsync(existing.UserId, ct)
            ?? throw new AuthenticationException("User not found.");
        if (!user.IsActive) throw new AuthenticationException("Account is deactivated.");

        var newTokenValue = jwt.GenerateRefreshToken();
        existing.Revoke(request.IpAddress, newTokenValue);
        await users.UpdateRefreshTokenAsync(existing, ct);

        var newToken = DomainRefreshToken.Issue(user.Id, newTokenValue, RefreshTokenLifetime, request.IpAddress);
        await users.AddRefreshTokenAsync(newToken, ct);

        var (roles, permissions) = await users.GetRolesAndPermissionsAsync(user.Id, ct);
        var accessToken = jwt.GenerateAccessToken(user, roles, permissions, out var expiresAt);

        await uow.SaveChangesAsync(ct);

        return new AuthResultDto(
            user.Id, user.Username, user.Email, user.FullName,
            roles, permissions, accessToken, expiresAt, newTokenValue, user.MustChangePassword);
    }
}
