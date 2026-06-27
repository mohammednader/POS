using MediatR;
using POS.Domain.Enums;

namespace POS.Application.Modules.Warehouses.Queries.GetWarehouses;

public record GetWarehouseByIdQuery(Guid Id) : IRequest<WarehouseDto?>;
public record GetAllWarehousesQuery : IRequest<IReadOnlyList<WarehouseDto>>;
public record WarehouseDto(Guid Id, string Code, string Name, WarehouseType Type, bool IsActive);
