using MediatR;

namespace POS.Application.Modules.Categories.Commands.CreateCategory;

public record CreateCategoryCommand(string Name, string NameAr, Guid? ParentCategoryId = null) : IRequest<Guid>;
