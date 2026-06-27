using MediatR;
using POS.Domain.Entities.Inventory;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Categories.Queries.GetAllCategories;

public class GetAllCategoriesQueryHandler(IGenericRepository<Category> repo)
    : IRequestHandler<GetAllCategoriesQuery, IReadOnlyList<CategoryDto>>
{
    public async Task<IReadOnlyList<CategoryDto>> Handle(GetAllCategoriesQuery request, CancellationToken ct)
    {
        var categories = await repo.GetAllAsync(ct);
        return categories.Select(c => new CategoryDto(c.Id, c.Name, c.NameAr, c.ParentCategoryId)).ToList();
    }
}
