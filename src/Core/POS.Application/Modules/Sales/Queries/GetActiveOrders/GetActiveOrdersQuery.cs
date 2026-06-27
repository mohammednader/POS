using MediatR;
namespace POS.Application.Modules.Sales.Queries.GetActiveOrders;
public record GetActiveOrdersQuery(Guid WarehouseId, Guid? ShiftSessionId = null)
    : IRequest<IReadOnlyList<OrderSummaryDto>>;
public record OrderSummaryDto(
    Guid Id,
    string OrderNumber,
    string Status,
    decimal TotalAmount,
    int ItemCount,
    DateTime CreatedAt
);
