using MediatR;
using POS.Domain.Entities.Inventory;
using POS.Domain.Enums;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Inventory.Commands.IssueGoods;

public class IssueGoodsCommandHandler(
    IGenericRepository<GoodsIssueNote> ginRepo,
    IGenericRepository<StockBalance> stockRepo,
    IGenericRepository<StockMovement> movementRepo,
    IUnitOfWork uow)
    : IRequestHandler<IssueGoodsCommand, Guid>
{
    public async Task<Guid> Handle(IssueGoodsCommand request, CancellationToken ct)
    {
        var ginNumber = $"GIN-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}";
        var gin = GoodsIssueNote.Create(ginNumber, request.SourceType, request.WarehouseId,
            request.ReasonCode, request.ReferenceDocumentId);

        var movementType = MapMovementType(request.SourceType);

        foreach (var line in request.Lines.Where(l => l.Quantity > 0))
        {
            var balances = await stockRepo.FindAsync(
                s => s.ProductId == line.ProductId && s.WarehouseId == request.WarehouseId, ct);
            var stock = balances.FirstOrDefault()
                ?? throw new InvalidOperationException($"No stock for product {line.ProductId} in warehouse {request.WarehouseId}.");

            var unitCost = stock.WeightedAverageCost;
            gin.AddLine(line.ProductId, line.Quantity, unitCost);
            stock.Decrease(line.Quantity);
            await stockRepo.UpdateAsync(stock, ct);

            var movement = StockMovement.Create(line.ProductId, request.WarehouseId, movementType,
                line.Quantity, unitCost, request.ReasonCode, "GIN", gin.Id, request.ReasonCode);
            await movementRepo.AddAsync(movement, ct);
        }

        gin.Confirm();
        await ginRepo.AddAsync(gin, ct);
        await uow.SaveChangesAsync(ct);
        return gin.Id;
    }

    private static StockMovementType MapMovementType(GINSourceType source) => source switch
    {
        GINSourceType.Sale => StockMovementType.Sale,
        GINSourceType.TransferOut => StockMovementType.TransferOut,
        GINSourceType.Waste => StockMovementType.Waste,
        GINSourceType.InternalConsumption => StockMovementType.Waste,
        GINSourceType.SupplierReturn => StockMovementType.SupplierReturn,
        GINSourceType.StockAdjustment => StockMovementType.StockAdjustmentShrinkage,
        _ => StockMovementType.Sale
    };
}
