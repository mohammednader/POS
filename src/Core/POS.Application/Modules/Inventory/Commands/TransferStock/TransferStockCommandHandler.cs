using MediatR;
using POS.Domain.Entities.Inventory;
using POS.Domain.Enums;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Inventory.Commands.TransferStock;

public class TransferStockCommandHandler(
    IGenericRepository<GoodsIssueNote> ginRepo,
    IGenericRepository<GoodsReceiptNote> grnRepo,
    IGenericRepository<StockBalance> stockRepo,
    IGenericRepository<StockMovement> movementRepo,
    IUnitOfWork uow)
    : IRequestHandler<TransferStockCommand, TransferStockResult>
{
    public async Task<TransferStockResult> Handle(TransferStockCommand request, CancellationToken ct)
    {
        if (request.SourceWarehouseId == request.DestinationWarehouseId)
            throw new InvalidOperationException("Source and destination warehouses must differ.");

        var ginNumber = $"GIN-TR-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}";
        var grnNumber = $"GRN-TR-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}";

        var gin = GoodsIssueNote.Create(ginNumber, GINSourceType.TransferOut, request.SourceWarehouseId, "Transfer");
        var grn = GoodsReceiptNote.Create(grnNumber, GRNSourceType.Transfer, request.DestinationWarehouseId, request.TransferredBy);

        foreach (var line in request.Lines.Where(l => l.Quantity > 0))
        {
            var srcBalances = await stockRepo.FindAsync(
                s => s.ProductId == line.ProductId && s.WarehouseId == request.SourceWarehouseId, ct);
            var srcStock = srcBalances.FirstOrDefault()
                ?? throw new InvalidOperationException($"No stock for product {line.ProductId} at source.");

            var unitCost = srcStock.WeightedAverageCost;

            gin.AddLine(line.ProductId, line.Quantity, unitCost);
            srcStock.Decrease(line.Quantity);
            await stockRepo.UpdateAsync(srcStock, ct);

            await movementRepo.AddAsync(StockMovement.Create(line.ProductId, request.SourceWarehouseId,
                StockMovementType.TransferOut, line.Quantity, unitCost, request.TransferredBy,
                "Transfer", gin.Id, "Transfer"), ct);

            grn.AddLine(line.ProductId, line.Quantity, line.Quantity, unitCost, null);

            var destBalances = await stockRepo.FindAsync(
                s => s.ProductId == line.ProductId && s.WarehouseId == request.DestinationWarehouseId, ct);
            var destStock = destBalances.FirstOrDefault() ?? StockBalance.Create(line.ProductId, request.DestinationWarehouseId);
            if (destBalances.Count == 0) await stockRepo.AddAsync(destStock, ct);
            destStock.Increase(line.Quantity, unitCost);
            if (destBalances.Count > 0) await stockRepo.UpdateAsync(destStock, ct);

            await movementRepo.AddAsync(StockMovement.Create(line.ProductId, request.DestinationWarehouseId,
                StockMovementType.TransferIn, line.Quantity, unitCost, request.TransferredBy,
                "Transfer", grn.Id, "Transfer"), ct);
        }

        gin.Confirm();
        grn.Confirm(request.TransferredBy);
        await ginRepo.AddAsync(gin, ct);
        await grnRepo.AddAsync(grn, ct);
        await uow.SaveChangesAsync(ct);
        return new TransferStockResult(gin.Id, grn.Id);
    }
}
