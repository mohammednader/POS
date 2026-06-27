using MediatR;
using Microsoft.AspNetCore.Mvc;
using POS.Application.Modules.Purchases.Commands.CreatePurchaseOrder;
namespace POS.WebAPI.Controllers;
[ApiController]
[Route("api/[controller]")]
public class PurchaseOrdersController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePurchaseOrderCommand command, CancellationToken ct)
    {
        var id = await mediator.Send(command, ct);
        return CreatedAtAction(nameof(Create), new { id }, new { id });
    }
}
