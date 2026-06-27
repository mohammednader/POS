using MediatR;
using POS.Domain.Enums;

namespace POS.Application.Modules.ReceiptOrders.Queries.GetReceiptOrders;

public record GetReceiptOrderByIdQuery(Guid Id) : IRequest<ReceiptOrderDto?>;
public record GetReceiptOrdersByStatusQuery(ReceiptOrderStatus Status) : IRequest<IReadOnlyList<ReceiptOrderDto>>;
public record GetReceiptOrdersByDateRangeQuery(DateTime FromDate, DateTime ToDate) : IRequest<IReadOnlyList<ReceiptOrderDto>>;

public record ReceiptOrderDto(
    Guid Id, string RoNumber, string Payer, decimal Amount, string Currency,
    PaymentMethod PaymentMethod, string? LinkedReference, Guid? LinkedDocumentId,
    string Status, string? VerifiedBy);
