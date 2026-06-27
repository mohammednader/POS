using MediatR;
namespace POS.Application.Modules.Purchases.Commands.CreatePurchaseOrder;
public record CreatePurchaseOrderCommand(
    Guid SupplierId,
    DateTime? ExpectedDeliveryDate,
    List<CreatePurchaseOrderLineDto> Lines
) : IRequest<Guid>;
public record CreatePurchaseOrderLineDto(Guid ProductId, decimal Quantity, decimal UnitCost);
