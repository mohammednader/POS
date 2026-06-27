using MediatR;
using Microsoft.AspNetCore.Mvc;
using POS.Application.Modules.Inventory.Commands.ReceiveGoods;
namespace POS.WebAPI.Controllers;
[ApiController]
[Route("api/[controller]")]
public class InventoryController(IMediator mediator) : ControllerBase
{
    [HttpPost("receive")]
    public async Task<IActionResult> ReceiveGoods([FromBody] ReceiveGoodsCommand command, CancellationToken ct)
    {
        var grnId = await mediator.Send(command, ct);
        return Ok(new { grnId });
    }
}
