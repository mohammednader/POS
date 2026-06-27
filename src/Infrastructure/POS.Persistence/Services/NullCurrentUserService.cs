using POS.Domain.Interfaces.Services;

namespace POS.Persistence.Services;

public class NullCurrentUserService : ICurrentUserService
{
    public string? UserId => null;
    public string? UserName => "system";
    public string? IpAddress => null;
    public string? UserAgent => null;
}
