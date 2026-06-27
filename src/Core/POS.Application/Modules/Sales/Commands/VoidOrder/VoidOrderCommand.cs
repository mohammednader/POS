using MediatR;
namespace POS.Application.Modules.Sales.Commands.VoidOrder;
public record VoidOrderCommand(Guid OrderId, string Reason) : IRequest<Unit>;
