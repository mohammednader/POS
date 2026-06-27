using MediatR;
using Microsoft.AspNetCore.Mvc;
using POS.Application.Modules.Expenses.Commands.CreateExpense;
using POS.Application.Modules.Expenses.Queries.GetExpenses;

namespace POS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExpensesController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetExpenseByIdQuery(id), ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetByDateRange(
        [FromQuery] DateTime from,
        [FromQuery] DateTime to,
        [FromQuery] string? category,
        [FromQuery] string? costCenter,
        CancellationToken ct)
        => Ok(await mediator.Send(new GetExpensesByDateRangeQuery(from, to, category, costCenter), ct));

    [HttpGet("summary-by-category")]
    public async Task<IActionResult> SummaryByCategory(
        [FromQuery] DateTime from,
        [FromQuery] DateTime to,
        CancellationToken ct)
        => Ok(await mediator.Send(new GetExpensesSummaryByCategoryQuery(from, to), ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateExpenseCommand cmd, CancellationToken ct)
    {
        var id = await mediator.Send(cmd, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }
}
