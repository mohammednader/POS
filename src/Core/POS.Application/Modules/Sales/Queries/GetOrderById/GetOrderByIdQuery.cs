using MediatR;
namespace POS.Application.Modules.Sales.Queries.GetOrderById;
public record GetOrderByIdQuery(Guid OrderId) : IRequest<OrderDto?>;
public record OrderDto(Guid Id, string OrderNumber, string Status, decimal TotalAmount,
    List<OrderLineDto> Lines, List<PaymentDto> Payments);
public record OrderLineDto(Guid ProductId, string ProductName, decimal Quantity, decimal UnitPrice, decimal LineTotal);
public record PaymentDto(string Method, decimal Amount);
