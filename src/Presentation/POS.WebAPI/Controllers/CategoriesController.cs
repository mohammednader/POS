using MediatR;
using Microsoft.AspNetCore.Mvc;
using POS.Application.Modules.Categories.Commands.CreateCategory;
using POS.Application.Modules.Categories.Queries.GetAllCategories;

namespace POS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await mediator.Send(new GetAllCategoriesQuery(), ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCategoryCommand cmd, CancellationToken ct)
        => Ok(new { id = await mediator.Send(cmd, ct) });
}
