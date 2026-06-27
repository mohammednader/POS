using MediatR;
using POS.Domain.Entities.Purchases;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Purchases.Queries.GetPurchaseOrders;

internal static class PurchaseOrderMapper
{
    public static PurchaseOrderDto ToDto(PurchaseOrder po) =>
        new(po.Id, po.PoNumber, po.SupplierId, po.Status.ToString(),
            po.ExpectedDeliveryDate, po.TotalAmount,
            po.Lines.Select(l => new PurchaseOrderLineDto(
                l.Id, l.ProductId, l.Quantity, l.UnitCost, l.ReceivedQuantity, l.TotalCost)).ToList());
}

public class GetPurchaseOrderByIdQueryHandler(IGenericRepository<PurchaseOrder> repo)
    : IRequestHandler<GetPurchaseOrderByIdQuery, PurchaseOrderDto?>
{
    public async Task<PurchaseOrderDto?> Handle(GetPurchaseOrderByIdQuery request, CancellationToken ct)
    {
        var po = await repo.GetByIdAsync(request.Id, ct);
        return po is null ? null : PurchaseOrderMapper.ToDto(po);
    }
}

public class GetAllPurchaseOrdersQueryHandler(IGenericRepository<PurchaseOrder> repo)
    : IRequestHandler<GetAllPurchaseOrdersQuery, IReadOnlyList<PurchaseOrderDto>>
{
    public async Task<IReadOnlyList<PurchaseOrderDto>> Handle(GetAllPurchaseOrdersQuery request, CancellationToken ct)
    {
        var list = request.Status == null
            ? await repo.GetAllAsync(ct)
            : await repo.FindAsync(p => p.Status == request.Status, ct);
        return list.Select(PurchaseOrderMapper.ToDto).ToList();
    }
}

public class GetPurchaseOrdersBySupplierQueryHandler(IGenericRepository<PurchaseOrder> repo)
    : IRequestHandler<GetPurchaseOrdersBySupplierQuery, IReadOnlyList<PurchaseOrderDto>>
{
    public async Task<IReadOnlyList<PurchaseOrderDto>> Handle(GetPurchaseOrdersBySupplierQuery request, CancellationToken ct)
    {
        var list = await repo.FindAsync(p =>
            p.SupplierId == request.SupplierId &&
            (request.Status == null || p.Status == request.Status), ct);
        return list.Select(PurchaseOrderMapper.ToDto).ToList();
    }
}
