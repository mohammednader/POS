using POS.Domain.Interfaces.Services;
using System.Security.Claims;

namespace POS.WebAPI.Services;

public class HttpCurrentUserService(IHttpContextAccessor accessor) : ICurrentUserService
{
    public string? UserId =>
        accessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

    public string? UserName =>
        accessor.HttpContext?.User?.Identity?.Name
        ?? accessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Name)
        ?? (accessor.HttpContext?.User?.Identity?.IsAuthenticated == true ? "authenticated" : "anonymous");

    public string? IpAddress =>
        accessor.HttpContext?.Connection?.RemoteIpAddress?.ToString();

    public string? UserAgent =>
        accessor.HttpContext?.Request?.Headers?.UserAgent.ToString();
}
