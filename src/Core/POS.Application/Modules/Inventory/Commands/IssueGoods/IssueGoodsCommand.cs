using MediatR;
using POS.Domain.Enums;

namespace POS.Application.Modules.Inventory.Commands.IssueGoods;

public record IssueGoodsCommand(
    GINSourceType SourceType,
    Guid WarehouseId,
    string ReasonCode,
    Guid? ReferenceDocumentId,
    List<IssueGoodsLineDto> Lines) : IRequest<Guid>;

public record IssueGoodsLineDto(Guid ProductId, decimal Quantity);
