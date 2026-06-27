using MediatR;
using POS.Domain.Entities.Inventory;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Products.Queries.GetProducts;

internal static class ProductMapper
{
    public static ProductDto ToDto(Product p) =>
        new(p.Id, p.Sku, p.Barcode, p.Name, p.NameAr, p.CategoryId, p.UnitOfMeasure,
            p.CostPrice, p.SellingPrice, p.TaxRate, p.IsActive, p.HasRecipe,
            p.ReorderPoint, p.MinStock, p.MaxStock, p.PreferredSupplierId, p.ImageUrl);
}

public class GetProductByIdQueryHandler(IGenericRepository<Product> repo)
    : IRequestHandler<GetProductByIdQuery, ProductDto?>
{
    public async Task<ProductDto?> Handle(GetProductByIdQuery request, CancellationToken ct)
    {
        var p = await repo.GetByIdAsync(request.Id, ct);
        return p is null ? null : ProductMapper.ToDto(p);
    }
}

public class GetAllProductsQueryHandler(IGenericRepository<Product> repo)
    : IRequestHandler<GetAllProductsQuery, IReadOnlyList<ProductDto>>
{
    public async Task<IReadOnlyList<ProductDto>> Handle(GetAllProductsQuery request, CancellationToken ct)
    {
        var list = await repo.GetAllAsync(ct);
        return list.Select(ProductMapper.ToDto).ToList();
    }
}

public class SearchProductsQueryHandler(IGenericRepository<Product> repo)
    : IRequestHandler<SearchProductsQuery, IReadOnlyList<ProductDto>>
{
    public async Task<IReadOnlyList<ProductDto>> Handle(SearchProductsQuery request, CancellationToken ct)
    {
        var term = (request.SearchTerm ?? "").ToLower();
        var list = await repo.FindAsync(p =>
            p.Name.ToLower().Contains(term) ||
            p.NameAr.Contains(term) ||
            p.Sku.ToLower().Contains(term) ||
            p.Barcode.Contains(term), ct);
        return list.Select(ProductMapper.ToDto).ToList();
    }
}

public class GetProductByBarcodeQueryHandler(IGenericRepository<Product> repo)
    : IRequestHandler<GetProductByBarcodeQuery, ProductDto?>
{
    public async Task<ProductDto?> Handle(GetProductByBarcodeQuery request, CancellationToken ct)
    {
        var list = await repo.FindAsync(p => p.Barcode == request.Barcode, ct);
        var p = list.FirstOrDefault();
        return p is null ? null : ProductMapper.ToDto(p);
    }
}

public class GetLowStockProductsQueryHandler(IGenericRepository<Product> repo)
    : IRequestHandler<GetLowStockProductsQuery, IReadOnlyList<ProductDto>>
{
    public async Task<IReadOnlyList<ProductDto>> Handle(GetLowStockProductsQuery request, CancellationToken ct)
    {
        var list = await repo.FindAsync(p => p.ReorderPoint > 0 && p.IsActive, ct);
        return list.Select(ProductMapper.ToDto).ToList();
    }
}
