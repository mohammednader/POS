using POS.Domain.Entities.Identity;

namespace POS.Domain.Interfaces.Services;

public interface IJwtTokenService
{
    string GenerateAccessToken(User user, IEnumerable<string> roles, IEnumerable<string> permissions, out DateTime expiresAt);
    string GenerateRefreshToken();
}
