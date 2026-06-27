using MediatR;

namespace POS.Application.Modules.Inventory.Commands.CycleCount;

public record CycleCountCommand(
    Guid WarehouseId,
    string CountedBy,
    List<CycleCountLineDto> Counts) : IRequest<int>;

public record CycleCountLineDto(Guid ProductId, decimal CountedQuantity);
