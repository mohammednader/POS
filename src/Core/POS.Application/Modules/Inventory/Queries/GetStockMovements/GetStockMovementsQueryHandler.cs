using MediatR;
using POS.Domain.Entities.Inventory;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Inventory.Queries.GetStockMovements;

public class GetStockMovementsQueryHandler(IGenericRepository<StockMovement> repo)
    : IRequestHandler<GetStockMovementsQuery, IReadOnlyList<StockMovementDto>>
{
    public async Task<IReadOnlyList<StockMovementDto>> Handle(GetStockMovementsQuery request, CancellationToken ct)
    {
        var list = await repo.FindAsync(m =>
            (request.ProductId == null || m.ProductId == request.ProductId) &&
            (request.WarehouseId == null || m.WarehouseId == request.WarehouseId) &&
            (request.FromDate == null || m.MovedAt >= request.FromDate) &&
            (request.ToDate == null || m.MovedAt <= request.ToDate) &&
            (request.MovementType == null || m.MovementType == request.MovementType), ct);

        return list.OrderByDescending(m => m.MovedAt).Select(m => new StockMovementDto(
            m.Id, m.ProductId, m.WarehouseId, m.MovementType.ToString(),
            m.Quantity, m.UnitCost, m.ReferenceDocumentType, m.ReferenceDocumentId,
            m.ReasonCode, m.MovedAt, m.MovedBy)).ToList();
    }
}
