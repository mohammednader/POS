using MediatR;
using POS.Domain.Entities.Sales;
using POS.Domain.Interfaces.Repositories;
namespace POS.Application.Modules.Sales.Commands.AddOrderLine;
public class AddOrderLineCommandHandler(IGenericRepository<Order> orderRepo, IUnitOfWork uow)
    : IRequestHandler<AddOrderLineCommand, Unit>
{
    public async Task<Unit> Handle(AddOrderLineCommand request, CancellationToken ct)
    {
        var order = await orderRepo.GetByIdAsync(request.OrderId, ct)
            ?? throw new KeyNotFoundException($"Order {request.OrderId} not found.");
        order.AddLine(request.ProductId, request.ProductName, request.Quantity,
            request.UnitPrice, request.TaxRate, request.DiscountAmount);
        await orderRepo.UpdateAsync(order, ct);
        await uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
