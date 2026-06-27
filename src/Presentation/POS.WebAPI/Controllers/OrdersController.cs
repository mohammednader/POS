using MediatR;
using Microsoft.AspNetCore.Mvc;
using POS.Application.Modules.Sales.Commands.AddOrderLine;
using POS.Application.Modules.Sales.Commands.CloseOrder;
using POS.Application.Modules.Sales.Commands.CreateOrder;
using POS.Application.Modules.Sales.Queries.GetOrderById;
namespace POS.WebAPI.Controllers;
[ApiController]
[Route("api/[controller]")]
public class OrdersController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderCommand command, CancellationToken ct)
    {
        var id = await mediator.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetOrderByIdQuery(id), ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost("{id:guid}/lines")]
    public async Task<IActionResult> AddLine(Guid id, [FromBody] AddOrderLineCommand command, CancellationToken ct)
    {
        var cmd = command with { OrderId = id };
        await mediator.Send(cmd, ct);
        return Ok();
    }

    [HttpPost("{id:guid}/close")]
    public async Task<IActionResult> Close(Guid id, CancellationToken ct)
    {
        var invoiceId = await mediator.Send(new CloseOrderCommand(id), ct);
        return Ok(new { invoiceId });
    }
}
