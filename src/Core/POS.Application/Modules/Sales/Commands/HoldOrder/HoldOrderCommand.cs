using MediatR;
namespace POS.Application.Modules.Sales.Commands.HoldOrder;
public record HoldOrderCommand(Guid OrderId) : IRequest<Unit>;
