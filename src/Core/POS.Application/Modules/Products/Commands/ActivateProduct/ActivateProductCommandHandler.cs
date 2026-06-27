using MediatR;
using POS.Domain.Entities.Inventory;
using POS.Domain.Interfaces.Repositories;
namespace POS.Application.Modules.Products.Commands.ActivateProduct;
public class ActivateProductCommandHandler(IGenericRepository<Product> repo, IUnitOfWork uow)
    : IRequestHandler<ActivateProductCommand, Unit>
{
    public async Task<Unit> Handle(ActivateProductCommand request, CancellationToken ct)
    {
        var product = await repo.GetByIdAsync(request.ProductId, ct)
            ?? throw new KeyNotFoundException($"Product '{request.ProductId}' not found.");
        product.Activate();
        await repo.UpdateAsync(product, ct);
        await uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
