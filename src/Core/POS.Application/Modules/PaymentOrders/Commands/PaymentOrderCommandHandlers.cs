using FluentValidation;
using MediatR;
using POS.Domain.Entities.Finance;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.PaymentOrders.Commands;

public class CreatePaymentOrderCommandHandler(IGenericRepository<PaymentOrder> repo, IUnitOfWork uow)
    : IRequestHandler<CreatePaymentOrderCommand, Guid>
{
    public async Task<Guid> Handle(CreatePaymentOrderCommand request, CancellationToken ct)
    {
        var number = $"PO-PAY-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}";
        var po = PaymentOrder.Create(number, request.Beneficiary, request.Amount,
            request.PaymentMethod, request.LinkedReference);
        await repo.AddAsync(po, ct);
        await uow.SaveChangesAsync(ct);
        return po.Id;
    }
}

public class SubmitPaymentOrderCommandHandler(IGenericRepository<PaymentOrder> repo, IUnitOfWork uow)
    : IRequestHandler<SubmitPaymentOrderCommand, Unit>
{
    public async Task<Unit> Handle(SubmitPaymentOrderCommand request, CancellationToken ct)
    {
        var po = await repo.GetByIdAsync(request.PaymentOrderId, ct)
            ?? throw new KeyNotFoundException($"PaymentOrder {request.PaymentOrderId} not found.");
        po.Submit();
        await repo.UpdateAsync(po, ct);
        await uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}

public class ApprovePaymentOrderCommandHandler(IGenericRepository<PaymentOrder> repo, IUnitOfWork uow)
    : IRequestHandler<ApprovePaymentOrderCommand, Unit>
{
    public async Task<Unit> Handle(ApprovePaymentOrderCommand request, CancellationToken ct)
    {
        var po = await repo.GetByIdAsync(request.PaymentOrderId, ct)
            ?? throw new KeyNotFoundException($"PaymentOrder {request.PaymentOrderId} not found.");
        po.Approve(request.Approver);
        await repo.UpdateAsync(po, ct);
        await uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}

public class MarkPaymentOrderPaidCommandHandler(IGenericRepository<PaymentOrder> repo, IUnitOfWork uow)
    : IRequestHandler<MarkPaymentOrderPaidCommand, Unit>
{
    public async Task<Unit> Handle(MarkPaymentOrderPaidCommand request, CancellationToken ct)
    {
        var po = await repo.GetByIdAsync(request.PaymentOrderId, ct)
            ?? throw new KeyNotFoundException($"PaymentOrder {request.PaymentOrderId} not found.");
        po.MarkPaid();
        await repo.UpdateAsync(po, ct);
        await uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}

public class ReconcilePaymentOrderCommandHandler(IGenericRepository<PaymentOrder> repo, IUnitOfWork uow)
    : IRequestHandler<ReconcilePaymentOrderCommand, Unit>
{
    public async Task<Unit> Handle(ReconcilePaymentOrderCommand request, CancellationToken ct)
    {
        var po = await repo.GetByIdAsync(request.PaymentOrderId, ct)
            ?? throw new KeyNotFoundException($"PaymentOrder {request.PaymentOrderId} not found.");
        po.Reconcile();
        await repo.UpdateAsync(po, ct);
        await uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}

public class CreatePaymentOrderCommandValidator : AbstractValidator<CreatePaymentOrderCommand>
{
    public CreatePaymentOrderCommandValidator()
    {
        RuleFor(x => x.Beneficiary).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Amount).GreaterThan(0);
    }
}
