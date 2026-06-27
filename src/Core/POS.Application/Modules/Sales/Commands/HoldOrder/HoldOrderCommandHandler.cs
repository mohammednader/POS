using MediatR;
using POS.Domain.Entities.Sales;
using POS.Domain.Interfaces.Repositories;
namespace POS.Application.Modules.Sales.Commands.HoldOrder;
public class HoldOrderCommandHandler(IGenericRepository<Order> repo, IUnitOfWork uow)
    : IRequestHandler<HoldOrderCommand, Unit>
{
    public async Task<Unit> Handle(HoldOrderCommand request, CancellationToken ct)
    {
        var order = await repo.GetByIdAsync(request.OrderId, ct)
            ?? throw new KeyNotFoundException($"Order {request.OrderId} not found.");
        order.Hold();
        await repo.UpdateAsync(order, ct);
        await uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
