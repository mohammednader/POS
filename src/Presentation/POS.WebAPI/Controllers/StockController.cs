using MediatR;
using Microsoft.AspNetCore.Mvc;
using POS.Application.Modules.Inventory.Commands.AdjustStock;
using POS.Application.Modules.Inventory.Commands.CycleCount;
using POS.Application.Modules.Inventory.Commands.IssueGoods;
using POS.Application.Modules.Inventory.Commands.TransferStock;
using POS.Application.Modules.Inventory.Queries.GetLowStockReport;
using POS.Application.Modules.Inventory.Queries.GetStockBalance;
using POS.Application.Modules.Inventory.Queries.GetStockMovements;
using POS.Domain.Enums;

namespace POS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StockController(IMediator mediator) : ControllerBase
{
    [HttpPost("issue")]
    public async Task<IActionResult> Issue([FromBody] IssueGoodsCommand cmd, CancellationToken ct)
        => Ok(new { ginId = await mediator.Send(cmd, ct) });

    [HttpPost("transfer")]
    public async Task<IActionResult> Transfer([FromBody] TransferStockCommand cmd, CancellationToken ct)
        => Ok(await mediator.Send(cmd, ct));

    [HttpPost("adjust")]
    public async Task<IActionResult> Adjust([FromBody] AdjustStockCommand cmd, CancellationToken ct)
        => Ok(new { movementId = await mediator.Send(cmd, ct) });

    [HttpPost("cycle-count")]
    public async Task<IActionResult> CycleCount([FromBody] CycleCountCommand cmd, CancellationToken ct)
        => Ok(new { variances = await mediator.Send(cmd, ct) });

    [HttpGet("balance")]
    public async Task<IActionResult> GetBalance([FromQuery] Guid productId, [FromQuery] Guid? warehouseId, CancellationToken ct)
        => Ok(await mediator.Send(new GetStockBalanceQuery(productId, warehouseId), ct));

    [HttpGet("movements")]
    public async Task<IActionResult> GetMovements(
        [FromQuery] Guid? productId,
        [FromQuery] Guid? warehouseId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] StockMovementType? movementType,
        CancellationToken ct)
        => Ok(await mediator.Send(new GetStockMovementsQuery(productId, warehouseId, from, to, movementType), ct));

    [HttpGet("low-stock")]
    public async Task<IActionResult> GetLowStock([FromQuery] Guid warehouseId, CancellationToken ct)
        => Ok(await mediator.Send(new GetLowStockReportQuery(warehouseId), ct));
}
