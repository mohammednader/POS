using MediatR;
using Microsoft.AspNetCore.Mvc;
using POS.Application.Modules.ReceiptOrders.Commands;
using POS.Application.Modules.ReceiptOrders.Queries.GetReceiptOrders;
using POS.Domain.Enums;

namespace POS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReceiptOrdersController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetReceiptOrderByIdQuery(id), ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetByStatus([FromQuery] ReceiptOrderStatus status, CancellationToken ct)
        => Ok(await mediator.Send(new GetReceiptOrdersByStatusQuery(status), ct));

    [HttpGet("by-date")]
    public async Task<IActionResult> GetByDate([FromQuery] DateTime from, [FromQuery] DateTime to, CancellationToken ct)
        => Ok(await mediator.Send(new GetReceiptOrdersByDateRangeQuery(from, to), ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateReceiptOrderCommand cmd, CancellationToken ct)
        => Ok(new { id = await mediator.Send(cmd, ct) });

    [HttpPost("{id:guid}/verify")]
    public async Task<IActionResult> Verify(Guid id, [FromBody] VerifyReceiptOrderRequest req, CancellationToken ct)
    {
        await mediator.Send(new VerifyReceiptOrderCommand(id, req.VerifiedBy), ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/post")]
    public async Task<IActionResult> Post(Guid id, CancellationToken ct)
    {
        await mediator.Send(new PostReceiptOrderCommand(id), ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/reconcile")]
    public async Task<IActionResult> Reconcile(Guid id, CancellationToken ct)
    {
        await mediator.Send(new ReconcileReceiptOrderCommand(id), ct);
        return NoContent();
    }
}

public record VerifyReceiptOrderRequest(string VerifiedBy);
