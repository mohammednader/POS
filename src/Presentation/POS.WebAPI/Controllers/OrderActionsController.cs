using MediatR;
using Microsoft.AspNetCore.Mvc;
using POS.Application.Modules.Sales.Commands.AddPayment;
using POS.Application.Modules.Sales.Commands.HoldOrder;
using POS.Application.Modules.Sales.Commands.RemoveOrderLine;
using POS.Application.Modules.Sales.Commands.VoidOrder;
using POS.Application.Modules.Sales.Queries.GetActiveOrders;
using POS.Application.Modules.Sales.Queries.GetOrdersByDateRange;
using POS.Domain.Enums;

namespace POS.WebAPI.Controllers;

[ApiController]
[Route("api/orders")]
public class OrderActionsController(IMediator mediator) : ControllerBase
{
    [HttpPost("{id:guid}/void")]
    public async Task<IActionResult> Void(Guid id, [FromBody] VoidOrderRequest req, CancellationToken ct)
    {
        await mediator.Send(new VoidOrderCommand(id, req.Reason), ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/hold")]
    public async Task<IActionResult> Hold(Guid id, CancellationToken ct)
    {
        await mediator.Send(new HoldOrderCommand(id), ct);
        return NoContent();
    }

    [HttpDelete("{id:guid}/lines/{lineId:guid}")]
    public async Task<IActionResult> RemoveLine(Guid id, Guid lineId, CancellationToken ct)
    {
        await mediator.Send(new RemoveOrderLineCommand(id, lineId), ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/payments")]
    public async Task<IActionResult> AddPayment(Guid id, [FromBody] AddPaymentRequest req, CancellationToken ct)
    {
        await mediator.Send(new AddPaymentCommand(id, req.Method, req.Amount, req.Reference), ct);
        return NoContent();
    }

    [HttpGet("active")]
    public async Task<IActionResult> GetActive([FromQuery] Guid warehouseId, [FromQuery] Guid? shiftSessionId, CancellationToken ct)
        => Ok(await mediator.Send(new GetActiveOrdersQuery(warehouseId, shiftSessionId), ct));

    [HttpGet("by-date")]
    public async Task<IActionResult> GetByDate(
        [FromQuery] Guid warehouseId,
        [FromQuery] DateTime from,
        [FromQuery] DateTime to,
        [FromQuery] OrderStatus? status,
        CancellationToken ct)
        => Ok(await mediator.Send(new GetOrdersByDateRangeQuery(warehouseId, from, to, status), ct));
}

public record VoidOrderRequest(string Reason);
public record AddPaymentRequest(PaymentMethod Method, decimal Amount, string? Reference);
