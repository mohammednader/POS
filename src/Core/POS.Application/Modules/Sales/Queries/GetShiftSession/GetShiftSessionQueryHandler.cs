using MediatR;
using POS.Domain.Entities.Sales;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Sales.Queries.GetShiftSession;

public class GetShiftSessionQueryHandler(IGenericRepository<ShiftSession> repo)
    : IRequestHandler<GetShiftSessionQuery, ShiftSessionDto?>
{
    public async Task<ShiftSessionDto?> Handle(GetShiftSessionQuery request, CancellationToken ct)
    {
        var s = await repo.GetByIdAsync(request.ShiftId, ct);
        return s is null ? null : new ShiftSessionDto(
            s.Id, s.CashierId, s.WarehouseId, s.OpeningFloat,
            s.ClosingCash, s.ExpectedCash, s.Variance, s.IsClosed, s.OpenedAt, s.ClosedAt);
    }
}
