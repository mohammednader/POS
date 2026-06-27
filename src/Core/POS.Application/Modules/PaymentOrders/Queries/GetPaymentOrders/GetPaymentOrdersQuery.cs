using MediatR;
using POS.Domain.Enums;

namespace POS.Application.Modules.PaymentOrders.Queries.GetPaymentOrders;

public record GetPaymentOrderByIdQuery(Guid Id) : IRequest<PaymentOrderDto?>;
public record GetPaymentOrdersByStatusQuery(PaymentOrderStatus Status) : IRequest<IReadOnlyList<PaymentOrderDto>>;
public record GetPendingApprovalPaymentOrdersQuery : IRequest<IReadOnlyList<PaymentOrderDto>>;

public record PaymentOrderDto(
    Guid Id, string PoNumber, string Beneficiary, decimal Amount, string Currency,
    PaymentMethod PaymentMethod, string? LinkedReference, Guid? LinkedDocumentId,
    string Status, string? ApprovedBy, DateTime? ApprovedAt, string? AttachmentUrl);
