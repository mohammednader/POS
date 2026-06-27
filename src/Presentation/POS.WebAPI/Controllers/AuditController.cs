using MediatR;
using Microsoft.AspNetCore.Mvc;
using POS.Application.Modules.Audit.Commands.LogUserAction;
using POS.Application.Modules.Audit.Queries.GetAuditLogs;
using POS.Domain.Enums;

namespace POS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuditController(IMediator mediator) : ControllerBase
{
    [HttpGet("by-entity")]
    public async Task<IActionResult> GetByEntity([FromQuery] string entityName, [FromQuery] string? entityId, CancellationToken ct)
        => Ok(await mediator.Send(new GetAuditLogsByEntityQuery(entityName, entityId), ct));

    [HttpGet("by-date")]
    public async Task<IActionResult> GetByDateRange([FromQuery] DateTime from, [FromQuery] DateTime to, [FromQuery] string? userId, CancellationToken ct)
        => Ok(await mediator.Send(new GetAuditLogsByDateRangeQuery(from, to, userId), ct));

    [HttpGet("user-actions")]
    public async Task<IActionResult> GetUserActions(
        [FromQuery] DateTime from,
        [FromQuery] DateTime to,
        [FromQuery] UserActionType? actionType,
        [FromQuery] string? userId,
        CancellationToken ct)
        => Ok(await mediator.Send(new GetUserActionLogsQuery(from, to, actionType, userId), ct));

    [HttpPost("log-action")]
    public async Task<IActionResult> LogAction([FromBody] LogUserActionCommand cmd, CancellationToken ct)
        => Ok(new { id = await mediator.Send(cmd, ct) });
}
