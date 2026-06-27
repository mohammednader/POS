using MediatR;
using POS.Domain.Entities.Sales;
using POS.Domain.Interfaces.Repositories;
namespace POS.Application.Modules.Sales.Queries.GetOrderById;
public class GetOrderByIdQueryHandler(IGenericRepository<Order> orderRepo)
    : IRequestHandler<GetOrderByIdQuery, OrderDto?>
{
    public async Task<OrderDto?> Handle(GetOrderByIdQuery request, CancellationToken ct)
    {
        var order = await orderRepo.GetByIdAsync(request.OrderId, ct);
        if (order is null) return null;
        return new OrderDto(
            order.Id, order.OrderNumber, order.Status.ToString(), order.TotalAmount,
            order.Lines.Select(l => new OrderLineDto(l.ProductId, l.ProductName, l.Quantity, l.UnitPrice, l.LineTotal)).ToList(),
            order.Payments.Select(p => new PaymentDto(p.Method.ToString(), p.Amount)).ToList()
        );
    }
}
