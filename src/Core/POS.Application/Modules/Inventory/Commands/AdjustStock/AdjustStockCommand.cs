using MediatR;

namespace POS.Application.Modules.Inventory.Commands.AdjustStock;

public record AdjustStockCommand(
    Guid WarehouseId,
    Guid ProductId,
    decimal NewQuantity,
    string Reason,
    string AdjustedBy) : IRequest<Guid>;
