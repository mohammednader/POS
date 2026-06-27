using FluentValidation;
using MediatR;
using POS.Domain.Entities.Finance;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.ReceiptOrders.Commands;

public class CreateReceiptOrderCommandHandler(IGenericRepository<ReceiptOrder> repo, IUnitOfWork uow)
    : IRequestHandler<CreateReceiptOrderCommand, Guid>
{
    public async Task<Guid> Handle(CreateReceiptOrderCommand request, CancellationToken ct)
    {
        var number = $"RO-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}";
        var ro = ReceiptOrder.Create(number, request.Payer, request.Amount,
            request.PaymentMethod, request.LinkedReference);
        await repo.AddAsync(ro, ct);
        await uow.SaveChangesAsync(ct);
        return ro.Id;
    }
}

public class VerifyReceiptOrderCommandHandler(IGenericRepository<ReceiptOrder> repo, IUnitOfWork uow)
    : IRequestHandler<VerifyReceiptOrderCommand, Unit>
{
    public async Task<Unit> Handle(VerifyReceiptOrderCommand request, CancellationToken ct)
    {
        var ro = await repo.GetByIdAsync(request.ReceiptOrderId, ct)
            ?? throw new KeyNotFoundException($"ReceiptOrder {request.ReceiptOrderId} not found.");
        ro.Verify(request.VerifiedBy);
        await repo.UpdateAsync(ro, ct);
        await uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}

public class PostReceiptOrderCommandHandler(IGenericRepository<ReceiptOrder> repo, IUnitOfWork uow)
    : IRequestHandler<PostReceiptOrderCommand, Unit>
{
    public async Task<Unit> Handle(PostReceiptOrderCommand request, CancellationToken ct)
    {
        var ro = await repo.GetByIdAsync(request.ReceiptOrderId, ct)
            ?? throw new KeyNotFoundException($"ReceiptOrder {request.ReceiptOrderId} not found.");
        ro.Post();
        await repo.UpdateAsync(ro, ct);
        await uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}

public class ReconcileReceiptOrderCommandHandler(IGenericRepository<ReceiptOrder> repo, IUnitOfWork uow)
    : IRequestHandler<ReconcileReceiptOrderCommand, Unit>
{
    public async Task<Unit> Handle(ReconcileReceiptOrderCommand request, CancellationToken ct)
    {
        var ro = await repo.GetByIdAsync(request.ReceiptOrderId, ct)
            ?? throw new KeyNotFoundException($"ReceiptOrder {request.ReceiptOrderId} not found.");
        ro.Reconcile();
        await repo.UpdateAsync(ro, ct);
        await uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}

public class CreateReceiptOrderCommandValidator : AbstractValidator<CreateReceiptOrderCommand>
{
    public CreateReceiptOrderCommandValidator()
    {
        RuleFor(x => x.Payer).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Amount).GreaterThan(0);
    }
}
