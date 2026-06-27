using MediatR;
using POS.Domain.Entities.Finance;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.ReceiptOrders.Queries.GetReceiptOrders;

internal static class ReceiptOrderMapper
{
    public static ReceiptOrderDto ToDto(ReceiptOrder ro) =>
        new(ro.Id, ro.RoNumber, ro.Payer, ro.Amount, ro.Currency, ro.PaymentMethod,
            ro.LinkedReference, ro.LinkedDocumentId, ro.Status.ToString(), ro.VerifiedBy);
}

public class GetReceiptOrderByIdQueryHandler(IGenericRepository<ReceiptOrder> repo)
    : IRequestHandler<GetReceiptOrderByIdQuery, ReceiptOrderDto?>
{
    public async Task<ReceiptOrderDto?> Handle(GetReceiptOrderByIdQuery request, CancellationToken ct)
    {
        var ro = await repo.GetByIdAsync(request.Id, ct);
        return ro is null ? null : ReceiptOrderMapper.ToDto(ro);
    }
}

public class GetReceiptOrdersByStatusQueryHandler(IGenericRepository<ReceiptOrder> repo)
    : IRequestHandler<GetReceiptOrdersByStatusQuery, IReadOnlyList<ReceiptOrderDto>>
{
    public async Task<IReadOnlyList<ReceiptOrderDto>> Handle(GetReceiptOrdersByStatusQuery request, CancellationToken ct)
    {
        var list = await repo.FindAsync(r => r.Status == request.Status, ct);
        return list.Select(ReceiptOrderMapper.ToDto).ToList();
    }
}

public class GetReceiptOrdersByDateRangeQueryHandler(IGenericRepository<ReceiptOrder> repo)
    : IRequestHandler<GetReceiptOrdersByDateRangeQuery, IReadOnlyList<ReceiptOrderDto>>
{
    public async Task<IReadOnlyList<ReceiptOrderDto>> Handle(GetReceiptOrdersByDateRangeQuery request, CancellationToken ct)
    {
        var list = await repo.FindAsync(r =>
            r.CreatedAt >= request.FromDate && r.CreatedAt <= request.ToDate, ct);
        return list.OrderByDescending(r => r.CreatedAt).Select(ReceiptOrderMapper.ToDto).ToList();
    }
}
