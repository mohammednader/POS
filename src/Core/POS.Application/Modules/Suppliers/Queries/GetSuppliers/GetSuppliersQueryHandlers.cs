using MediatR;
using POS.Domain.Entities.Purchases;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Suppliers.Queries.GetSuppliers;

public class GetSupplierByIdQueryHandler(IGenericRepository<Supplier> repo)
    : IRequestHandler<GetSupplierByIdQuery, SupplierDto?>
{
    public async Task<SupplierDto?> Handle(GetSupplierByIdQuery request, CancellationToken ct)
    {
        var s = await repo.GetByIdAsync(request.Id, ct);
        return s is null ? null : new SupplierDto(s.Id, s.Name, s.TaxNumber, s.Phone, s.Email, s.PaymentTermsDays, s.OutstandingBalance, s.IsActive);
    }
}

public class GetAllSuppliersQueryHandler(IGenericRepository<Supplier> repo)
    : IRequestHandler<GetAllSuppliersQuery, IReadOnlyList<SupplierDto>>
{
    public async Task<IReadOnlyList<SupplierDto>> Handle(GetAllSuppliersQuery request, CancellationToken ct)
    {
        var list = await repo.GetAllAsync(ct);
        return list.Select(s => new SupplierDto(s.Id, s.Name, s.TaxNumber, s.Phone, s.Email, s.PaymentTermsDays, s.OutstandingBalance, s.IsActive)).ToList();
    }
}
