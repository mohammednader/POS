using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using POS.Application.Common.Exceptions;
using POS.Application.Modules.Users.Commands.CreateUser;
using POS.Application.Modules.Users.Commands.DeleteUser;
using POS.Application.Modules.Users.Commands.ResetUserPassword;
using POS.Application.Modules.Users.Commands.SetUserActive;
using POS.Application.Modules.Users.Commands.UpdateUser;
using POS.Application.Modules.Users.Queries.GetUsers;
using POS.Domain.Common;

namespace POS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? search, CancellationToken ct)
        => Ok(await mediator.Send(new GetUsersQuery(search), ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetUserByIdQuery(id), ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserCommand cmd, CancellationToken ct)
    {
        try
        {
            var id = await mediator.Send(cmd, ct);
            return CreatedAtAction(nameof(Get), new { id }, new { id });
        }
        catch (ConflictException ex) { return Conflict(new { error = ex.Message }); }
        catch (NotFoundException ex) { return BadRequest(new { error = ex.Message }); }
        catch (ValidationException ex) { return BadRequest(new { errors = ex.Errors }); }
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateUserCommand body, CancellationToken ct)
    {
        if (id != body.Id) return BadRequest(new { error = "ID mismatch." });
        try
        {
            await mediator.Send(body, ct);
            return NoContent();
        }
        catch (NotFoundException ex) { return NotFound(new { error = ex.Message }); }
        catch (ConflictException ex) { return Conflict(new { error = ex.Message }); }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        try
        {
            await mediator.Send(new DeleteUserCommand(id), ct);
            return NoContent();
        }
        catch (NotFoundException ex) { return NotFound(new { error = ex.Message }); }
    }

    [HttpPost("{id:guid}/active")]
    public async Task<IActionResult> SetActive(Guid id, [FromBody] SetActiveRequest body, CancellationToken ct)
    {
        try
        {
            await mediator.Send(new SetUserActiveCommand(id, body.IsActive), ct);
            return NoContent();
        }
        catch (NotFoundException ex) { return NotFound(new { error = ex.Message }); }
    }

    [HttpPost("{id:guid}/reset-password")]
    public async Task<IActionResult> ResetPassword(Guid id, [FromBody] ResetPasswordRequest body, CancellationToken ct)
    {
        try
        {
            await mediator.Send(new ResetUserPasswordCommand(id, body.NewPassword, body.MustChangePassword), ct);
            return NoContent();
        }
        catch (NotFoundException ex) { return NotFound(new { error = ex.Message }); }
    }
}

public record SetActiveRequest(bool IsActive);
public record ResetPasswordRequest(string NewPassword, bool MustChangePassword = true);
