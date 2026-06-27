using MediatR;
using POS.Domain.Enums;

namespace POS.Application.Modules.ReceiptOrders.Commands;

public record CreateReceiptOrderCommand(
    string Payer,
    decimal Amount,
    PaymentMethod PaymentMethod,
    string Currency = "SAR",
    string? LinkedReference = null,
    Guid? LinkedDocumentId = null) : IRequest<Guid>;

public record VerifyReceiptOrderCommand(Guid ReceiptOrderId, string VerifiedBy) : IRequest<Unit>;
public record PostReceiptOrderCommand(Guid ReceiptOrderId) : IRequest<Unit>;
public record ReconcileReceiptOrderCommand(Guid ReceiptOrderId) : IRequest<Unit>;
