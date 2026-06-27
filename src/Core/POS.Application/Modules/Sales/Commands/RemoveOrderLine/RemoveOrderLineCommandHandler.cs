using MediatR;
using POS.Domain.Entities.Sales;
using POS.Domain.Interfaces.Repositories;
namespace POS.Application.Modules.Sales.Commands.RemoveOrderLine;
public class RemoveOrderLineCommandHandler(IGenericRepository<Order> repo, IUnitOfWork uow)
    : IRequestHandler<RemoveOrderLineCommand, Unit>
{
    public async Task<Unit> Handle(RemoveOrderLineCommand request, CancellationToken ct)
    {
        var order = await repo.GetByIdAsync(request.OrderId, ct)
            ?? throw new KeyNotFoundException($"Order {request.OrderId} not found.");
        order.RemoveLine(request.LineId);
        await repo.UpdateAsync(order, ct);
        await uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
