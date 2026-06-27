using MediatR;
using POS.Domain.Entities.Inventory;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Categories.Commands.CreateCategory;

public class CreateCategoryCommandHandler(IGenericRepository<Category> repo, IUnitOfWork uow)
    : IRequestHandler<CreateCategoryCommand, Guid>
{
    public async Task<Guid> Handle(CreateCategoryCommand request, CancellationToken ct)
    {
        var category = Category.Create(request.Name, request.NameAr, request.ParentCategoryId);
        await repo.AddAsync(category, ct);
        await uow.SaveChangesAsync(ct);
        return category.Id;
    }
}
