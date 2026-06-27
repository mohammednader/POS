using MediatR;
using POS.Domain.Enums;

namespace POS.Application.Modules.PaymentOrders.Commands;

public record CreatePaymentOrderCommand(
    string Beneficiary,
    decimal Amount,
    PaymentMethod PaymentMethod,
    string Currency = "SAR",
    string? LinkedReference = null,
    Guid? LinkedDocumentId = null,
    string? AttachmentUrl = null) : IRequest<Guid>;

public record SubmitPaymentOrderCommand(Guid PaymentOrderId) : IRequest<Unit>;
public record ApprovePaymentOrderCommand(Guid PaymentOrderId, string Approver) : IRequest<Unit>;
public record MarkPaymentOrderPaidCommand(Guid PaymentOrderId) : IRequest<Unit>;
public record ReconcilePaymentOrderCommand(Guid PaymentOrderId) : IRequest<Unit>;
