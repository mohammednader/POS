using MediatR;
using POS.Domain.Entities.Inventory;
using POS.Domain.Enums;
using POS.Domain.Interfaces.Repositories;
namespace POS.Application.Modules.Inventory.Commands.ReceiveGoods;
public class ReceiveGoodsCommandHandler(
    IGenericRepository<GoodsReceiptNote> grnRepo,
    IGenericRepository<StockBalance> stockRepo,
    IGenericRepository<StockMovement> movementRepo,
    IUnitOfWork uow)
    : IRequestHandler<ReceiveGoodsCommand, Guid>
{
    public async Task<Guid> Handle(ReceiveGoodsCommand request, CancellationToken ct)
    {
        var grnNumber = $"GRN-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}";
        var grn = GoodsReceiptNote.Create(grnNumber, request.SourceType, request.WarehouseId,
            request.ReceivedBy, request.LinkedPurchaseOrderId);

        foreach (var line in request.Lines)
            grn.AddLine(line.ProductId, line.OrderedQty, line.ReceivedQty, line.UnitCost, line.Notes);

        grn.Confirm(request.ReceivedBy);
        await grnRepo.AddAsync(grn, ct);

        foreach (var line in request.Lines.Where(l => l.ReceivedQty > 0))
        {
            var stockBalances = await stockRepo.FindAsync(
                s => s.ProductId == line.ProductId && s.WarehouseId == request.WarehouseId, ct);
            var stock = stockBalances.FirstOrDefault() ?? StockBalance.Create(line.ProductId, request.WarehouseId);

            if (stockBalances.Count == 0) await stockRepo.AddAsync(stock, ct);
            stock.Increase(line.ReceivedQty, line.UnitCost);
            if (stockBalances.Count > 0) await stockRepo.UpdateAsync(stock, ct);

            var movement = StockMovement.Create(line.ProductId, request.WarehouseId,
                StockMovementType.PurchaseReceipt, line.ReceivedQty, line.UnitCost,
                request.ReceivedBy, "GRN", grn.Id);
            await movementRepo.AddAsync(movement, ct);
        }

        await uow.SaveChangesAsync(ct);
        return grn.Id;
    }
}
