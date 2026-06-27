using MediatR;
using POS.Domain.Enums;

namespace POS.Application.Modules.Warehouses.Commands.CreateWarehouse;

public record CreateWarehouseCommand(string Code, string Name, WarehouseType Type) : IRequest<Guid>;
