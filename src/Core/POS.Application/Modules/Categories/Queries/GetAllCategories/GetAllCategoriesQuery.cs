using MediatR;

namespace POS.Application.Modules.Categories.Queries.GetAllCategories;

public record GetAllCategoriesQuery : IRequest<IReadOnlyList<CategoryDto>>;
public record CategoryDto(Guid Id, string Name, string NameAr, Guid? ParentCategoryId);
