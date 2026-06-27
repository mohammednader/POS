using MediatR;
using Microsoft.AspNetCore.Mvc;
using POS.Application.Modules.Purchases.Commands.PurchaseOrderActions;
using POS.Application.Modules.Purchases.Queries.GetPurchaseOrders;
using POS.Domain.Enums;

namespace POS.WebAPI.Controllers;

[ApiController]
[Route("api/purchase-orders")]
public class PurchaseOrderActionsController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetPurchaseOrderByIdQuery(id), ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PurchaseOrderStatus? status, CancellationToken ct)
        => Ok(await mediator.Send(new GetAllPurchaseOrdersQuery(status), ct));

    [HttpGet("by-supplier/{supplierId:guid}")]
    public async Task<IActionResult> GetBySupplier(Guid supplierId, [FromQuery] PurchaseOrderStatus? status, CancellationToken ct)
        => Ok(await mediator.Send(new GetPurchaseOrdersBySupplierQuery(supplierId, status), ct));

    [HttpPost("{id:guid}/submit")]
    public async Task<IActionResult> Submit(Guid id, CancellationToken ct)
    {
        await mediator.Send(new SubmitPurchaseOrderCommand(id), ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/approve")]
    public async Task<IActionResult> Approve(Guid id, [FromBody] ApprovePoRequest req, CancellationToken ct)
    {
        await mediator.Send(new ApprovePurchaseOrderCommand(id, req.ApprovedBy), ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken ct)
    {
        await mediator.Send(new CancelPurchaseOrderCommand(id), ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/mark-sent")]
    public async Task<IActionResult> MarkSent(Guid id, CancellationToken ct)
    {
        await mediator.Send(new MarkPurchaseOrderSentCommand(id), ct);
        return NoContent();
    }
}

public record ApprovePoRequest(string ApprovedBy);
