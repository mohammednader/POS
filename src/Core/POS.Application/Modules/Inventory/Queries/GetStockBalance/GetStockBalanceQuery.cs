using MediatR;

namespace POS.Application.Modules.Inventory.Queries.GetStockBalance;

public record GetStockBalanceQuery(Guid ProductId, Guid? WarehouseId = null) : IRequest<IReadOnlyList<StockBalanceDto>>;

public record StockBalanceDto(
    Guid ProductId,
    Guid WarehouseId,
    decimal QuantityOnHand,
    decimal QuantityReserved,
    decimal QuantityAvailable,
    decimal WeightedAverageCost,
    DateTime LastUpdated);
