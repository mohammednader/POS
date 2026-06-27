using MediatR;
namespace POS.Application.Modules.Sales.Commands.RemoveOrderLine;
public record RemoveOrderLineCommand(Guid OrderId, Guid LineId) : IRequest<Unit>;
