using MediatR;

namespace POS.Application.Modules.Inventory.Commands.TransferStock;

public record TransferStockCommand(
    Guid SourceWarehouseId,
    Guid DestinationWarehouseId,
    string TransferredBy,
    List<TransferStockLineDto> Lines) : IRequest<TransferStockResult>;

public record TransferStockLineDto(Guid ProductId, decimal Quantity);
public record TransferStockResult(Guid SourceGinId, Guid DestinationGrnId);
