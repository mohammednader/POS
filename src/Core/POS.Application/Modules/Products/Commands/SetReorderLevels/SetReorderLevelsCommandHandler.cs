using MediatR;
using POS.Domain.Entities.Inventory;
using POS.Domain.Interfaces.Repositories;
namespace POS.Application.Modules.Products.Commands.SetReorderLevels;
public class SetReorderLevelsCommandHandler(IGenericRepository<Product> repo, IUnitOfWork uow)
    : IRequestHandler<SetReorderLevelsCommand, Unit>
{
    public async Task<Unit> Handle(SetReorderLevelsCommand request, CancellationToken ct)
    {
        var product = await repo.GetByIdAsync(request.ProductId, ct)
            ?? throw new KeyNotFoundException($"Product '{request.ProductId}' not found.");
        product.SetReorderLevels(request.ReorderPoint, request.Min, request.Max);
        await repo.UpdateAsync(product, ct);
        await uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
