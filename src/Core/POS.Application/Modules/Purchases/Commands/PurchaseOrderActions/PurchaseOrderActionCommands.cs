using MediatR;

namespace POS.Application.Modules.Purchases.Commands.PurchaseOrderActions;

public record SubmitPurchaseOrderCommand(Guid PurchaseOrderId) : IRequest<Unit>;
public record ApprovePurchaseOrderCommand(Guid PurchaseOrderId, string ApprovedBy) : IRequest<Unit>;
public record CancelPurchaseOrderCommand(Guid PurchaseOrderId) : IRequest<Unit>;
public record MarkPurchaseOrderSentCommand(Guid PurchaseOrderId) : IRequest<Unit>;
