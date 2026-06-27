using MediatR;
using POS.Domain.Enums;

namespace POS.Application.Modules.Purchases.Queries.GetPurchaseOrders;

public record GetPurchaseOrderByIdQuery(Guid Id) : IRequest<PurchaseOrderDto?>;
public record GetAllPurchaseOrdersQuery(PurchaseOrderStatus? Status = null) : IRequest<IReadOnlyList<PurchaseOrderDto>>;
public record GetPurchaseOrdersBySupplierQuery(Guid SupplierId, PurchaseOrderStatus? Status = null) : IRequest<IReadOnlyList<PurchaseOrderDto>>;

public record PurchaseOrderDto(
    Guid Id,
    string PoNumber,
    Guid SupplierId,
    string Status,
    DateTime? ExpectedDeliveryDate,
    decimal TotalAmount,
    List<PurchaseOrderLineDto> Lines);

public record PurchaseOrderLineDto(
    Guid Id,
    Guid ProductId,
    decimal Quantity,
    decimal UnitCost,
    decimal ReceivedQuantity,
    decimal TotalCost);
