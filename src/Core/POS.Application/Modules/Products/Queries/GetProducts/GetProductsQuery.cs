using MediatR;

namespace POS.Application.Modules.Products.Queries.GetProducts;

public record GetProductByIdQuery(Guid Id) : IRequest<ProductDto?>;
public record GetAllProductsQuery : IRequest<IReadOnlyList<ProductDto>>;
public record SearchProductsQuery(string SearchTerm) : IRequest<IReadOnlyList<ProductDto>>;
public record GetProductByBarcodeQuery(string Barcode) : IRequest<ProductDto?>;
public record GetLowStockProductsQuery : IRequest<IReadOnlyList<ProductDto>>;

public record ProductDto(
    Guid Id,
    string Sku,
    string Barcode,
    string Name,
    string NameAr,
    Guid CategoryId,
    string UnitOfMeasure,
    decimal CostPrice,
    decimal SellingPrice,
    decimal TaxRate,
    bool IsActive,
    bool HasRecipe,
    decimal ReorderPoint,
    decimal MinStock,
    decimal MaxStock,
    Guid? PreferredSupplierId,
    string? ImageUrl);
