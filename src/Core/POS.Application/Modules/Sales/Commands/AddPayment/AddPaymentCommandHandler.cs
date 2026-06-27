using MediatR;
using POS.Domain.Entities.Sales;
using POS.Domain.Interfaces.Repositories;
namespace POS.Application.Modules.Sales.Commands.AddPayment;
public class AddPaymentCommandHandler(IGenericRepository<Order> repo, IUnitOfWork uow)
    : IRequestHandler<AddPaymentCommand, Unit>
{
    public async Task<Unit> Handle(AddPaymentCommand request, CancellationToken ct)
    {
        var order = await repo.GetByIdAsync(request.OrderId, ct)
            ?? throw new KeyNotFoundException($"Order {request.OrderId} not found.");
        order.AddPayment(request.Method, request.Amount, request.Reference);
        await repo.UpdateAsync(order, ct);
        await uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
