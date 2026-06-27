using MediatR;
using POS.Domain.Entities.Sales;
using POS.Domain.Enums;
using POS.Domain.Interfaces.Repositories;
namespace POS.Application.Modules.Sales.Commands.CloseShift;
public class CloseShiftCommandHandler(
    IGenericRepository<ShiftSession> shiftRepo,
    IGenericRepository<Order> orderRepo,
    IUnitOfWork uow)
    : IRequestHandler<CloseShiftCommand, Unit>
{
    public async Task<Unit> Handle(CloseShiftCommand request, CancellationToken ct)
    {
        var shift = await shiftRepo.GetByIdAsync(request.ShiftId, ct)
            ?? throw new KeyNotFoundException($"Shift {request.ShiftId} not found.");

        var orders = await orderRepo.FindAsync(o => o.ShiftSessionId == request.ShiftId, ct);
        var cashCollected = orders
            .SelectMany(o => o.Payments)
            .Where(p => p.Method == PaymentMethod.Cash)
            .Sum(p => p.Amount);

        var expectedCash = shift.OpeningFloat + cashCollected;
        shift.Close(request.ClosingCash, expectedCash);
        await shiftRepo.UpdateAsync(shift, ct);
        await uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
