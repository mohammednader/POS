using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using POS.Application.Common.Exceptions;
using POS.Application.Modules.Auth.Commands.ChangePassword;
using POS.Application.Modules.Auth.Commands.Login;
using POS.Application.Modules.Auth.Commands.RefreshToken;
using POS.Application.Modules.Auth.Commands.Register;
using POS.Application.Modules.Auth.Queries.GetCurrentUser;
using POS.Domain.Interfaces.Services;

namespace POS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IMediator mediator, ICurrentUserService currentUser) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest body, CancellationToken ct)
    {
        try
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            var result = await mediator.Send(new LoginCommand(body.UsernameOrEmail, body.Password, ip), ct);
            return Ok(result);
        }
        catch (AuthenticationException ex) { return Unauthorized(new { error = ex.Message }); }
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterCommand cmd, CancellationToken ct)
    {
        try
        {
            var id = await mediator.Send(cmd, ct);
            return Created($"/api/users/{id}", new { id });
        }
        catch (ConflictException ex) { return Conflict(new { error = ex.Message }); }
        catch (NotFoundException ex) { return BadRequest(new { error = ex.Message }); }
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest body, CancellationToken ct)
    {
        try
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            var result = await mediator.Send(new RefreshTokenCommand(body.RefreshToken, ip), ct);
            return Ok(result);
        }
        catch (AuthenticationException ex) { return Unauthorized(new { error = ex.Message }); }
    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest body, CancellationToken ct)
    {
        if (!Guid.TryParse(currentUser.UserId, out var userId))
            return Unauthorized();
        try
        {
            await mediator.Send(new ChangePasswordCommand(userId, body.CurrentPassword, body.NewPassword), ct);
            return NoContent();
        }
        catch (AuthenticationException ex) { return BadRequest(new { error = ex.Message }); }
        catch (NotFoundException ex) { return NotFound(new { error = ex.Message }); }
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> Me(CancellationToken ct)
    {
        if (!Guid.TryParse(currentUser.UserId, out var userId))
            return Unauthorized();
        var result = await mediator.Send(new GetCurrentUserQuery(userId), ct);
        return result is null ? NotFound() : Ok(result);
    }
}

public record LoginRequest(string UsernameOrEmail, string Password);
public record RefreshRequest(string RefreshToken);
public record ChangePasswordRequest(string CurrentPassword, string NewPassword);
