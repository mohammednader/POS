using MediatR;
namespace POS.Application.Modules.Sales.Commands.CloseOrder;
public record CloseOrderCommand(Guid OrderId) : IRequest<Guid>;
