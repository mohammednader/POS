using MediatR;
using Microsoft.AspNetCore.Mvc;
using POS.Application.Modules.Warehouses.Commands.CreateWarehouse;
using POS.Application.Modules.Warehouses.Queries.GetWarehouses;

namespace POS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WarehousesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await mediator.Send(new GetAllWarehousesQuery(), ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetWarehouseByIdQuery(id), ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateWarehouseCommand cmd, CancellationToken ct)
    {
        var id = await mediator.Send(cmd, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }
}
