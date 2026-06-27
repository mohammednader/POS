using MediatR;
using POS.Domain.Entities.Inventory;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Inventory.Queries.GetStockBalance;

public class GetStockBalanceQueryHandler(IGenericRepository<StockBalance> repo)
    : IRequestHandler<GetStockBalanceQuery, IReadOnlyList<StockBalanceDto>>
{
    public async Task<IReadOnlyList<StockBalanceDto>> Handle(GetStockBalanceQuery request, CancellationToken ct)
    {
        var list = await repo.FindAsync(s =>
            s.ProductId == request.ProductId &&
            (request.WarehouseId == null || s.WarehouseId == request.WarehouseId), ct);

        return list.Select(s => new StockBalanceDto(
            s.ProductId, s.WarehouseId, s.QuantityOnHand, s.QuantityReserved,
            s.QuantityAvailable, s.WeightedAverageCost, s.LastUpdated)).ToList();
    }
}
