using MediatR;
namespace POS.Application.Modules.Products.Commands.CreateProduct;
public record CreateProductCommand(
    string Sku,
    string Barcode,
    string Name,
    string NameAr,
    Guid CategoryId,
    decimal CostPrice,
    decimal SellingPrice,
    string Uom = "PCS",
    decimal TaxRate = 0.15m,
    decimal ReorderPoint = 0,
    decimal MinStock = 0,
    decimal MaxStock = 0
) : IRequest<Guid>;
