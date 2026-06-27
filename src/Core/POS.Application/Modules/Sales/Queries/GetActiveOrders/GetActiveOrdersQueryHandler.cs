using MediatR;
using POS.Domain.Entities.Sales;
using POS.Domain.Enums;
using POS.Domain.Interfaces.Repositories;
namespace POS.Application.Modules.Sales.Queries.GetActiveOrders;
public class GetActiveOrdersQueryHandler(IGenericRepository<Order> orderRepo)
    : IRequestHandler<GetActiveOrdersQuery, IReadOnlyList<OrderSummaryDto>>
{
    public async Task<IReadOnlyList<OrderSummaryDto>> Handle(GetActiveOrdersQuery request, CancellationToken ct)
    {
        var orders = await orderRepo.FindAsync(
            o => o.WarehouseId == request.WarehouseId
                 && o.Status != OrderStatus.Closed
                 && o.Status != OrderStatus.Voided
                 && (request.ShiftSessionId == null || o.ShiftSessionId == request.ShiftSessionId),
            ct);

        return orders
            .Select(o => new OrderSummaryDto(
                o.Id,
                o.OrderNumber,
                o.Status.ToString(),
                o.TotalAmount,
                o.Lines.Count,
                o.CreatedAt))
            .ToList();
    }
}
