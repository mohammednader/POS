using MediatR;
namespace POS.Application.Modules.Sales.Commands.CreateOrder;
public record CreateOrderCommand(
    Guid ShiftSessionId,
    Guid WarehouseId,
    string SalesChannel = "WalkIn",
    Guid? CustomerId = null,
    string? TableReference = null
) : IRequest<Guid>;
