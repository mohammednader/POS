using MediatR;
using POS.Domain.Enums;

namespace POS.Application.Modules.Sales.Queries.GetOrdersByDateRange;

public record GetOrdersByDateRangeQuery(Guid WarehouseId, DateTime FromDate, DateTime ToDate, OrderStatus? Status = null)
    : IRequest<IReadOnlyList<OrderSummaryDto>>;

public record OrderSummaryDto(Guid Id, string OrderNumber, string Status, decimal TotalAmount, int ItemCount, DateTime CreatedAt);
