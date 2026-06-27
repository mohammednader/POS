using MediatR;
using POS.Domain.Entities.Inventory;
using POS.Domain.Interfaces.Repositories;
namespace POS.Application.Modules.Products.Commands.UpdateProductCost;
public class UpdateProductCostCommandHandler(IGenericRepository<Product> repo, IUnitOfWork uow)
    : IRequestHandler<UpdateProductCostCommand, Unit>
{
    public async Task<Unit> Handle(UpdateProductCostCommand request, CancellationToken ct)
    {
        var product = await repo.GetByIdAsync(request.ProductId, ct)
            ?? throw new KeyNotFoundException($"Product '{request.ProductId}' not found.");
        product.UpdateCost(request.NewCost);
        await repo.UpdateAsync(product, ct);
        await uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
