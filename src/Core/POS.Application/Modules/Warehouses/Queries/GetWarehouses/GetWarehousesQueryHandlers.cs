using MediatR;
using POS.Domain.Entities.Inventory;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Warehouses.Queries.GetWarehouses;

public class GetWarehouseByIdQueryHandler(IGenericRepository<Warehouse> repo)
    : IRequestHandler<GetWarehouseByIdQuery, WarehouseDto?>
{
    public async Task<WarehouseDto?> Handle(GetWarehouseByIdQuery request, CancellationToken ct)
    {
        var w = await repo.GetByIdAsync(request.Id, ct);
        return w is null ? null : new WarehouseDto(w.Id, w.Code, w.Name, w.Type, w.IsActive);
    }
}

public class GetAllWarehousesQueryHandler(IGenericRepository<Warehouse> repo)
    : IRequestHandler<GetAllWarehousesQuery, IReadOnlyList<WarehouseDto>>
{
    public async Task<IReadOnlyList<WarehouseDto>> Handle(GetAllWarehousesQuery request, CancellationToken ct)
    {
        var list = await repo.GetAllAsync(ct);
        return list.Select(w => new WarehouseDto(w.Id, w.Code, w.Name, w.Type, w.IsActive)).ToList();
    }
}
