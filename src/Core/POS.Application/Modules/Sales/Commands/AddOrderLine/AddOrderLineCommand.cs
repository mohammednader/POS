using MediatR;
namespace POS.Application.Modules.Sales.Commands.AddOrderLine;
public record AddOrderLineCommand(
    Guid OrderId, Guid ProductId, string ProductName,
    decimal Quantity, decimal UnitPrice, decimal TaxRate,
    decimal DiscountAmount = 0
) : IRequest<Unit>;
