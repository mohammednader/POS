using MediatR;
using POS.Domain.Entities.Inventory;
using POS.Domain.Enums;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Inventory.Commands.AdjustStock;

public class AdjustStockCommandHandler(
    IGenericRepository<StockBalance> stockRepo,
    IGenericRepository<StockMovement> movementRepo,
    IUnitOfWork uow)
    : IRequestHandler<AdjustStockCommand, Guid>
{
    public async Task<Guid> Handle(AdjustStockCommand request, CancellationToken ct)
    {
        var balances = await stockRepo.FindAsync(
            s => s.ProductId == request.ProductId && s.WarehouseId == request.WarehouseId, ct);
        var stock = balances.FirstOrDefault() ?? StockBalance.Create(request.ProductId, request.WarehouseId);
        if (balances.Count == 0) await stockRepo.AddAsync(stock, ct);

        var diff = request.NewQuantity - stock.QuantityOnHand;
        var type = diff >= 0 ? StockMovementType.StockAdjustmentSurplus : StockMovementType.StockAdjustmentShrinkage;
        var qty = Math.Abs(diff);

        if (diff > 0) stock.Increase(qty, stock.WeightedAverageCost);
        else if (diff < 0) stock.Decrease(qty);

        if (balances.Count > 0) await stockRepo.UpdateAsync(stock, ct);

        var movement = StockMovement.Create(request.ProductId, request.WarehouseId, type,
            qty, stock.WeightedAverageCost, request.AdjustedBy, "Adjustment", null, request.Reason);
        await movementRepo.AddAsync(movement, ct);

        await uow.SaveChangesAsync(ct);
        return movement.Id;
    }
}
