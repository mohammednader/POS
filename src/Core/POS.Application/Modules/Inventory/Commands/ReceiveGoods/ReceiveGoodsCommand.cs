using MediatR;
using POS.Domain.Enums;
namespace POS.Application.Modules.Inventory.Commands.ReceiveGoods;
public record ReceiveGoodsCommand(
    GRNSourceType SourceType,
    Guid WarehouseId,
    string ReceivedBy,
    Guid? LinkedPurchaseOrderId,
    List<ReceiveGoodsLineDto> Lines
) : IRequest<Guid>;
public record ReceiveGoodsLineDto(Guid ProductId, decimal OrderedQty, decimal ReceivedQty, decimal UnitCost, string? Notes);
