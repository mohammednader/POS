using MediatR;
using POS.Domain.Entities.Purchases;
using POS.Domain.Interfaces.Repositories;
namespace POS.Application.Modules.Purchases.Commands.CreatePurchaseOrder;
public class CreatePurchaseOrderCommandHandler(IGenericRepository<PurchaseOrder> poRepo, IUnitOfWork uow)
    : IRequestHandler<CreatePurchaseOrderCommand, Guid>
{
    public async Task<Guid> Handle(CreatePurchaseOrderCommand request, CancellationToken ct)
    {
        var poNumber = $"PO-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}";
        var po = PurchaseOrder.Create(poNumber, request.SupplierId, request.ExpectedDeliveryDate);
        foreach (var line in request.Lines)
            po.AddLine(line.ProductId, line.Quantity, line.UnitCost);
        await poRepo.AddAsync(po, ct);
        await uow.SaveChangesAsync(ct);
        return po.Id;
    }
}
