using MediatR;
using Microsoft.AspNetCore.Mvc;
using POS.Application.Modules.Reporting.Queries.GetAnalytics;

namespace POS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnalyticsController(IMediator mediator) : ControllerBase
{
    [HttpGet("sales-by-category")]
    public async Task<IActionResult> SalesByCategory(
        [FromQuery] Guid warehouseId,
        [FromQuery] DateTime from,
        [FromQuery] DateTime to,
        CancellationToken ct)
        => Ok(await mediator.Send(new GetSalesByCategoryQuery(warehouseId, from, to), ct));

    [HttpGet("sales-by-payment-method")]
    public async Task<IActionResult> SalesByPaymentMethod(
        [FromQuery] Guid warehouseId,
        [FromQuery] DateTime from,
        [FromQuery] DateTime to,
        CancellationToken ct)
        => Ok(await mediator.Send(new GetSalesByPaymentMethodQuery(warehouseId, from, to), ct));

    [HttpGet("cash-flow")]
    public async Task<IActionResult> CashFlow(
        [FromQuery] Guid warehouseId,
        [FromQuery] DateTime from,
        [FromQuery] DateTime to,
        CancellationToken ct)
        => Ok(await mediator.Send(new GetCashFlowReportQuery(warehouseId, from, to), ct));

    [HttpGet("profitability")]
    public async Task<IActionResult> Profitability(
        [FromQuery] Guid warehouseId,
        [FromQuery] DateTime from,
        [FromQuery] DateTime to,
        CancellationToken ct)
        => Ok(await mediator.Send(new GetProfitabilityReportQuery(warehouseId, from, to), ct));
}
