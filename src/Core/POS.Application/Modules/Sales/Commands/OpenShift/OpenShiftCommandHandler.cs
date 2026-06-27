using MediatR;
using POS.Domain.Entities.Sales;
using POS.Domain.Interfaces.Repositories;
namespace POS.Application.Modules.Sales.Commands.OpenShift;
public class OpenShiftCommandHandler(IGenericRepository<ShiftSession> repo, IUnitOfWork uow)
    : IRequestHandler<OpenShiftCommand, Guid>
{
    public async Task<Guid> Handle(OpenShiftCommand request, CancellationToken ct)
    {
        var shift = ShiftSession.Open(request.CashierId, request.WarehouseId, request.OpeningFloat);
        await repo.AddAsync(shift, ct);
        await uow.SaveChangesAsync(ct);
        return shift.Id;
    }
}
