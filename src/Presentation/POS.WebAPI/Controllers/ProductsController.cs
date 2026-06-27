using MediatR;
using Microsoft.AspNetCore.Mvc;
using POS.Application.Modules.Products.Commands.ActivateProduct;
using POS.Application.Modules.Products.Commands.AddProductRecipeLine;
using POS.Application.Modules.Products.Commands.CreateProduct;
using POS.Application.Modules.Products.Commands.DeactivateProduct;
using POS.Application.Modules.Products.Commands.SetReorderLevels;
using POS.Application.Modules.Products.Commands.UpdateProductCost;
using POS.Application.Modules.Products.Commands.UpdateProductPrice;
using POS.Application.Modules.Products.Queries.GetProducts;

namespace POS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await mediator.Send(new GetAllProductsQuery(), ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetProductByIdQuery(id), ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string term, CancellationToken ct)
        => Ok(await mediator.Send(new SearchProductsQuery(term), ct));

    [HttpGet("by-barcode/{barcode}")]
    public async Task<IActionResult> GetByBarcode(string barcode, CancellationToken ct)
    {
        var result = await mediator.Send(new GetProductByBarcodeQuery(barcode), ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("low-stock")]
    public async Task<IActionResult> GetLowStock(CancellationToken ct)
        => Ok(await mediator.Send(new GetLowStockProductsQuery(), ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductCommand cmd, CancellationToken ct)
    {
        var id = await mediator.Send(cmd, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:guid}/price")]
    public async Task<IActionResult> UpdatePrice(Guid id, [FromBody] decimal newPrice, CancellationToken ct)
    {
        await mediator.Send(new UpdateProductPriceCommand(id, newPrice), ct);
        return NoContent();
    }

    [HttpPut("{id:guid}/cost")]
    public async Task<IActionResult> UpdateCost(Guid id, [FromBody] decimal newCost, CancellationToken ct)
    {
        await mediator.Send(new UpdateProductCostCommand(id, newCost), ct);
        return NoContent();
    }

    [HttpPut("{id:guid}/reorder-levels")]
    public async Task<IActionResult> SetReorderLevels(Guid id, [FromBody] SetReorderLevelsCommand cmd, CancellationToken ct)
    {
        await mediator.Send(cmd with { ProductId = id }, ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/activate")]
    public async Task<IActionResult> Activate(Guid id, CancellationToken ct)
    {
        await mediator.Send(new ActivateProductCommand(id), ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct)
    {
        await mediator.Send(new DeactivateProductCommand(id), ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/recipe-lines")]
    public async Task<IActionResult> AddRecipeLine(Guid id, [FromBody] AddProductRecipeLineCommand cmd, CancellationToken ct)
    {
        await mediator.Send(cmd with { ProductId = id }, ct);
        return NoContent();
    }
}
