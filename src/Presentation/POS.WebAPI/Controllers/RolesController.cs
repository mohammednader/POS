using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using POS.Application.Common.Exceptions;
using POS.Application.Modules.Roles.Commands.CreateRole;
using POS.Application.Modules.Roles.Commands.DeleteRole;
using POS.Application.Modules.Roles.Commands.UpdateRole;
using POS.Application.Modules.Roles.Queries.GetRoles;

namespace POS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RolesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct)
        => Ok(await mediator.Send(new GetRolesQuery(), ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetRoleByIdQuery(id), ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("permissions")]
    [AllowAnonymous]
    public async Task<IActionResult> Permissions(CancellationToken ct)
        => Ok(await mediator.Send(new GetPermissionsQuery(), ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRoleCommand cmd, CancellationToken ct)
    {
        try
        {
            var id = await mediator.Send(cmd, ct);
            return CreatedAtAction(nameof(Get), new { id }, new { id });
        }
        catch (ConflictException ex) { return Conflict(new { error = ex.Message }); }
        catch (ValidationException ex) { return BadRequest(new { errors = ex.Errors }); }
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateRoleCommand body, CancellationToken ct)
    {
        if (id != body.Id) return BadRequest(new { error = "ID mismatch." });
        try
        {
            await mediator.Send(body, ct);
            return NoContent();
        }
        catch (NotFoundException ex) { return NotFound(new { error = ex.Message }); }
        catch (ConflictException ex) { return Conflict(new { error = ex.Message }); }
        catch (ValidationException ex) { return BadRequest(new { errors = ex.Errors }); }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        try
        {
            await mediator.Send(new DeleteRoleCommand(id), ct);
            return NoContent();
        }
        catch (NotFoundException ex) { return NotFound(new { error = ex.Message }); }
        catch (ConflictException ex) { return Conflict(new { error = ex.Message }); }
    }
}
