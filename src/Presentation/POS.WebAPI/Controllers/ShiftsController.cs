using MediatR;
using Microsoft.AspNetCore.Mvc;
using POS.Application.Modules.Sales.Commands.OpenShift;
using POS.Application.Modules.Sales.Commands.CloseShift;
using POS.Application.Modules.Sales.Queries.GetShiftSession;

namespace POS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ShiftsController(IMediator mediator) : ControllerBase
{
    [HttpPost("open")]
    public async Task<IActionResult> Open([FromBody] OpenShiftCommand cmd, CancellationToken ct)
        => Ok(new { shiftId = await mediator.Send(cmd, ct) });

    [HttpPost("{id:guid}/close")]
    public async Task<IActionResult> Close(Guid id, [FromBody] CloseShiftRequest req, CancellationToken ct)
    {
        await mediator.Send(new CloseShiftCommand(id, req.ClosingCash), ct);
        return NoContent();
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetShiftSessionQuery(id), ct);
        return result is null ? NotFound() : Ok(result);
    }
}

public record CloseShiftRequest(decimal ClosingCash);
