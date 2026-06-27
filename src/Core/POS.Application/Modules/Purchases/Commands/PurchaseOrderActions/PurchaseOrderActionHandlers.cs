using MediatR;
using POS.Domain.Entities.Purchases;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Purchases.Commands.PurchaseOrderActions;

public class SubmitPurchaseOrderCommandHandler(IGenericRepository<PurchaseOrder> repo, IUnitOfWork uow)
    : IRequestHandler<SubmitPurchaseOrderCommand, Unit>
{
    public async Task<Unit> Handle(SubmitPurchaseOrderCommand request, CancellationToken ct)
    {
        var po = await repo.GetByIdAsync(request.PurchaseOrderId, ct)
            ?? throw new KeyNotFoundException($"PurchaseOrder {request.PurchaseOrderId} not found.");
        po.Submit();
        await repo.UpdateAsync(po, ct);
        await uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}

public class ApprovePurchaseOrderCommandHandler(IGenericRepository<PurchaseOrder> repo, IUnitOfWork uow)
    : IRequestHandler<ApprovePurchaseOrderCommand, Unit>
{
    public async Task<Unit> Handle(ApprovePurchaseOrderCommand request, CancellationToken ct)
    {
        var po = await repo.GetByIdAsync(request.PurchaseOrderId, ct)
            ?? throw new KeyNotFoundException($"PurchaseOrder {request.PurchaseOrderId} not found.");
        po.Approve();
        await repo.UpdateAsync(po, ct);
        await uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}

public class CancelPurchaseOrderCommandHandler(IGenericRepository<PurchaseOrder> repo, IUnitOfWork uow)
    : IRequestHandler<CancelPurchaseOrderCommand, Unit>
{
    public async Task<Unit> Handle(CancelPurchaseOrderCommand request, CancellationToken ct)
    {
        var po = await repo.GetByIdAsync(request.PurchaseOrderId, ct)
            ?? throw new KeyNotFoundException($"PurchaseOrder {request.PurchaseOrderId} not found.");
        po.Cancel();
        await repo.UpdateAsync(po, ct);
        await uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}

public class MarkPurchaseOrderSentCommandHandler(IGenericRepository<PurchaseOrder> repo, IUnitOfWork uow)
    : IRequestHandler<MarkPurchaseOrderSentCommand, Unit>
{
    public async Task<Unit> Handle(MarkPurchaseOrderSentCommand request, CancellationToken ct)
    {
        var po = await repo.GetByIdAsync(request.PurchaseOrderId, ct)
            ?? throw new KeyNotFoundException($"PurchaseOrder {request.PurchaseOrderId} not found.");
        po.MarkSent();
        await repo.UpdateAsync(po, ct);
        await uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
