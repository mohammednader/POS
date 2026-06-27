using MediatR;
using Microsoft.AspNetCore.Mvc;
using POS.Application.Modules.Reporting.Queries.GetDailyReport;
namespace POS.WebAPI.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ReportsController(IMediator mediator) : ControllerBase
{
    [HttpGet("daily")]
    public async Task<IActionResult> GetDailyReport([FromQuery] DateTime date, [FromQuery] Guid warehouseId, CancellationToken ct)
    {
        var report = await mediator.Send(new GetDailyReportQuery(date, warehouseId), ct);
        return Ok(report);
    }
}
