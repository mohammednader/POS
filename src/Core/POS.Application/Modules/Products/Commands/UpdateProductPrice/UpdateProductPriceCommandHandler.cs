using MediatR;
using POS.Domain.Entities.Inventory;
using POS.Domain.Interfaces.Repositories;
namespace POS.Application.Modules.Products.Commands.UpdateProductPrice;
public class UpdateProductPriceCommandHandler(IGenericRepository<Product> repo, IUnitOfWork uow)
    : IRequestHandler<UpdateProductPriceCommand, Unit>
{
    public async Task<Unit> Handle(UpdateProductPriceCommand request, CancellationToken ct)
    {
        var product = await repo.GetByIdAsync(request.ProductId, ct)
            ?? throw new KeyNotFoundException($"Product '{request.ProductId}' not found.");
        product.UpdatePrice(request.NewPrice);
        await repo.UpdateAsync(product, ct);
        await uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
