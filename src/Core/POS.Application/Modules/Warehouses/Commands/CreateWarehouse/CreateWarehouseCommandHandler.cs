using FluentValidation;
using MediatR;
using POS.Domain.Entities.Inventory;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Warehouses.Commands.CreateWarehouse;

public class CreateWarehouseCommandHandler(IGenericRepository<Warehouse> repo, IUnitOfWork uow)
    : IRequestHandler<CreateWarehouseCommand, Guid>
{
    public async Task<Guid> Handle(CreateWarehouseCommand request, CancellationToken ct)
    {
        var existing = await repo.FindAsync(w => w.Code == request.Code, ct);
        if (existing.Count > 0)
            throw new InvalidOperationException($"Warehouse code '{request.Code}' already exists.");

        var warehouse = Warehouse.Create(request.Code, request.Name, request.Type);
        await repo.AddAsync(warehouse, ct);
        await uow.SaveChangesAsync(ct);
        return warehouse.Id;
    }
}

public class CreateWarehouseCommandValidator : AbstractValidator<CreateWarehouseCommand>
{
    public CreateWarehouseCommandValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}
