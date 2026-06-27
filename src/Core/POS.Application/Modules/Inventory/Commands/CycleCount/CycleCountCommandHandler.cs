using MediatR;
using POS.Domain.Entities.Inventory;
using POS.Domain.Enums;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Inventory.Commands.CycleCount;

public class CycleCountCommandHandler(
    IGenericRepository<StockBalance> stockRepo,
    IGenericRepository<StockMovement> movementRepo,
    IUnitOfWork uow)
    : IRequestHandler<CycleCountCommand, int>
{
    public async Task<int> Handle(CycleCountCommand request, CancellationToken ct)
    {
        var variances = 0;
        foreach (var line in request.Counts)
        {
            var balances = await stockRepo.FindAsync(
                s => s.ProductId == line.ProductId && s.WarehouseId == request.WarehouseId, ct);
            var stock = balances.FirstOrDefault() ?? StockBalance.Create(line.ProductId, request.WarehouseId);
            if (balances.Count == 0) await stockRepo.AddAsync(stock, ct);

            var diff = line.CountedQuantity - stock.QuantityOnHand;
            if (diff == 0) continue;
            variances++;

            var type = diff > 0 ? StockMovementType.StockAdjustmentSurplus : StockMovementType.StockAdjustmentShrinkage;
            var qty = Math.Abs(diff);
            if (diff > 0) stock.Increase(qty, stock.WeightedAverageCost);
            else stock.Decrease(qty);
            if (balances.Count > 0) await stockRepo.UpdateAsync(stock, ct);

            await movementRepo.AddAsync(StockMovement.Create(line.ProductId, request.WarehouseId, type,
                qty, stock.WeightedAverageCost, request.CountedBy, "CycleCount", null, "CycleCount"), ct);
        }

        await uow.SaveChangesAsync(ct);
        return variances;
    }
}
