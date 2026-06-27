using MediatR;
using POS.Domain.Entities.Inventory;
using POS.Domain.Interfaces.Repositories;
namespace POS.Application.Modules.Products.Commands.CreateProduct;
public class CreateProductCommandHandler(IGenericRepository<Product> repo, IUnitOfWork uow)
    : IRequestHandler<CreateProductCommand, Guid>
{
    public async Task<Guid> Handle(CreateProductCommand request, CancellationToken ct)
    {
        var existingBySku = await repo.FindAsync(p => p.Sku == request.Sku, ct);
        if (existingBySku.Any())
            throw new InvalidOperationException($"Product with SKU '{request.Sku}' already exists.");

        var existingByBarcode = await repo.FindAsync(p => p.Barcode == request.Barcode, ct);
        if (existingByBarcode.Any())
            throw new InvalidOperationException($"Product with barcode '{request.Barcode}' already exists.");

        var product = Product.Create(
            request.Sku, request.Barcode, request.Name, request.NameAr,
            request.CategoryId, request.CostPrice, request.SellingPrice, request.Uom);

        if (request.ReorderPoint > 0 || request.MinStock > 0 || request.MaxStock > 0)
            product.SetReorderLevels(request.ReorderPoint, request.MinStock, request.MaxStock);

        await repo.AddAsync(product, ct);
        await uow.SaveChangesAsync(ct);
        return product.Id;
    }
}
