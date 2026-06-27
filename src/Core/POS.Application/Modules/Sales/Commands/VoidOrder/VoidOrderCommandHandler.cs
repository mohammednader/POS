using MediatR;
using POS.Domain.Entities.Sales;
using POS.Domain.Interfaces.Repositories;
namespace POS.Application.Modules.Sales.Commands.VoidOrder;
public class VoidOrderCommandHandler(IGenericRepository<Order> repo, IUnitOfWork uow)
    : IRequestHandler<VoidOrderCommand, Unit>
{
    public async Task<Unit> Handle(VoidOrderCommand request, CancellationToken ct)
    {
        var order = await repo.GetByIdAsync(request.OrderId, ct)
            ?? throw new KeyNotFoundException($"Order {request.OrderId} not found.");
        order.Void(request.Reason);
        await repo.UpdateAsync(order, ct);
        await uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
