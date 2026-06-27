using MediatR;
using POS.Domain.Entities.Finance;
using POS.Domain.Enums;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.PaymentOrders.Queries.GetPaymentOrders;

internal static class PaymentOrderMapper
{
    public static PaymentOrderDto ToDto(PaymentOrder po) =>
        new(po.Id, po.PoNumber, po.Beneficiary, po.Amount, po.Currency, po.PaymentMethod,
            po.LinkedReference, po.LinkedDocumentId, po.Status.ToString(), po.ApprovedBy, po.ApprovedAt, po.AttachmentUrl);
}

public class GetPaymentOrderByIdQueryHandler(IGenericRepository<PaymentOrder> repo)
    : IRequestHandler<GetPaymentOrderByIdQuery, PaymentOrderDto?>
{
    public async Task<PaymentOrderDto?> Handle(GetPaymentOrderByIdQuery request, CancellationToken ct)
    {
        var po = await repo.GetByIdAsync(request.Id, ct);
        return po is null ? null : PaymentOrderMapper.ToDto(po);
    }
}

public class GetPaymentOrdersByStatusQueryHandler(IGenericRepository<PaymentOrder> repo)
    : IRequestHandler<GetPaymentOrdersByStatusQuery, IReadOnlyList<PaymentOrderDto>>
{
    public async Task<IReadOnlyList<PaymentOrderDto>> Handle(GetPaymentOrdersByStatusQuery request, CancellationToken ct)
    {
        var list = await repo.FindAsync(p => p.Status == request.Status, ct);
        return list.Select(PaymentOrderMapper.ToDto).ToList();
    }
}

public class GetPendingApprovalPaymentOrdersQueryHandler(IGenericRepository<PaymentOrder> repo)
    : IRequestHandler<GetPendingApprovalPaymentOrdersQuery, IReadOnlyList<PaymentOrderDto>>
{
    public async Task<IReadOnlyList<PaymentOrderDto>> Handle(GetPendingApprovalPaymentOrdersQuery request, CancellationToken ct)
    {
        var list = await repo.FindAsync(p => p.Status == PaymentOrderStatus.PendingApproval, ct);
        return list.Select(PaymentOrderMapper.ToDto).ToList();
    }
}
