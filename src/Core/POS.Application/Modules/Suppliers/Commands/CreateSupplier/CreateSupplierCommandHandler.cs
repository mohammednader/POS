using FluentValidation;
using MediatR;
using POS.Domain.Entities.Purchases;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Suppliers.Commands.CreateSupplier;

public class CreateSupplierCommandHandler(IGenericRepository<Supplier> repo, IUnitOfWork uow)
    : IRequestHandler<CreateSupplierCommand, Guid>
{
    public async Task<Guid> Handle(CreateSupplierCommand request, CancellationToken ct)
    {
        var supplier = Supplier.Create(request.Name, request.TaxNumber, request.PaymentTermsDays);
        await repo.AddAsync(supplier, ct);
        await uow.SaveChangesAsync(ct);
        return supplier.Id;
    }
}

public class CreateSupplierCommandValidator : AbstractValidator<CreateSupplierCommand>
{
    public CreateSupplierCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.PaymentTermsDays).GreaterThanOrEqualTo(0);
    }
}
