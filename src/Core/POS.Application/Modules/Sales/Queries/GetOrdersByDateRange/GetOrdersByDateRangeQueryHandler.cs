using MediatR;
using POS.Domain.Entities.Sales;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Sales.Queries.GetOrdersByDateRange;

public class GetOrdersByDateRangeQueryHandler(IGenericRepository<Order> repo)
    : IRequestHandler<GetOrdersByDateRangeQuery, IReadOnlyList<OrderSummaryDto>>
{
    public async Task<IReadOnlyList<OrderSummaryDto>> Handle(GetOrdersByDateRangeQuery request, CancellationToken ct)
    {
        var orders = await repo.FindAsync(o =>
            o.WarehouseId == request.WarehouseId &&
            o.CreatedAt >= request.FromDate &&
            o.CreatedAt <= request.ToDate &&
            (request.Status == null || o.Status == request.Status), ct);

        return orders
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new OrderSummaryDto(o.Id, o.OrderNumber, o.Status.ToString(), o.TotalAmount, o.Lines.Count, o.CreatedAt))
            .ToList();
    }
}
