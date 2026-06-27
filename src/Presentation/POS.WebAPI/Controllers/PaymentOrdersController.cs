using MediatR;
using Microsoft.AspNetCore.Mvc;
using POS.Application.Modules.PaymentOrders.Commands;
using POS.Application.Modules.PaymentOrders.Queries.GetPaymentOrders;
using POS.Domain.Enums;

namespace POS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentOrdersController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetPaymentOrderByIdQuery(id), ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetByStatus([FromQuery] PaymentOrderStatus status, CancellationToken ct)
        => Ok(await mediator.Send(new GetPaymentOrdersByStatusQuery(status), ct));

    [HttpGet("pending-approval")]
    public async Task<IActionResult> GetPendingApproval(CancellationToken ct)
        => Ok(await mediator.Send(new GetPendingApprovalPaymentOrdersQuery(), ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePaymentOrderCommand cmd, CancellationToken ct)
        => Ok(new { id = await mediator.Send(cmd, ct) });

    [HttpPost("{id:guid}/submit")]
    public async Task<IActionResult> Submit(Guid id, CancellationToken ct)
    {
        await mediator.Send(new SubmitPaymentOrderCommand(id), ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/approve")]
    public async Task<IActionResult> Approve(Guid id, [FromBody] ApprovePaymentOrderRequest req, CancellationToken ct)
    {
        await mediator.Send(new ApprovePaymentOrderCommand(id, req.Approver), ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/mark-paid")]
    public async Task<IActionResult> MarkPaid(Guid id, CancellationToken ct)
    {
        await mediator.Send(new MarkPaymentOrderPaidCommand(id), ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/reconcile")]
    public async Task<IActionResult> Reconcile(Guid id, CancellationToken ct)
    {
        await mediator.Send(new ReconcilePaymentOrderCommand(id), ct);
        return NoContent();
    }
}

public record ApprovePaymentOrderRequest(string Approver);
