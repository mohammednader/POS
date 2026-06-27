using MediatR;

namespace POS.Application.Modules.Inventory.Queries.GetLowStockReport;

public record GetLowStockReportQuery(Guid WarehouseId) : IRequest<IReadOnlyList<LowStockDto>>;

public record LowStockDto(
    Guid ProductId,
    string ProductName,
    string Sku,
    Guid WarehouseId,
    decimal CurrentQuantity,
    decimal ReorderPoint,
    decimal MinStock);
