using MediatR;
using POS.Domain.Entities.Inventory;
using POS.Domain.Interfaces.Repositories;
namespace POS.Application.Modules.Products.Commands.DeactivateProduct;
public class DeactivateProductCommandHandler(IGenericRepository<Product> repo, IUnitOfWork uow)
    : IRequestHandler<DeactivateProductCommand, Unit>
{
    public async Task<Unit> Handle(DeactivateProductCommand request, CancellationToken ct)
    {
        var product = await repo.GetByIdAsync(request.ProductId, ct)
            ?? throw new KeyNotFoundException($"Product '{request.ProductId}' not found.");
        product.Deactivate();
        await repo.UpdateAsync(product, ct);
        await uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
