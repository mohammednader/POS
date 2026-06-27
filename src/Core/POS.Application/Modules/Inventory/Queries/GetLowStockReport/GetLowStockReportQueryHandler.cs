using MediatR;
using POS.Domain.Entities.Inventory;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Inventory.Queries.GetLowStockReport;

public class GetLowStockReportQueryHandler(
    IGenericRepository<Product> productRepo,
    IGenericRepository<StockBalance> stockRepo)
    : IRequestHandler<GetLowStockReportQuery, IReadOnlyList<LowStockDto>>
{
    public async Task<IReadOnlyList<LowStockDto>> Handle(GetLowStockReportQuery request, CancellationToken ct)
    {
        var products = await productRepo.FindAsync(p => p.ReorderPoint > 0 && p.IsActive, ct);
        var balances = await stockRepo.FindAsync(s => s.WarehouseId == request.WarehouseId, ct);
        var balanceLookup = balances.ToDictionary(b => b.ProductId, b => b.QuantityOnHand);

        var result = new List<LowStockDto>();
        foreach (var p in products)
        {
            var current = balanceLookup.GetValueOrDefault(p.Id);
            if (current <= p.ReorderPoint)
            {
                result.Add(new LowStockDto(p.Id, p.Name, p.Sku, request.WarehouseId, current, p.ReorderPoint, p.MinStock));
            }
        }
        return result;
    }
}
