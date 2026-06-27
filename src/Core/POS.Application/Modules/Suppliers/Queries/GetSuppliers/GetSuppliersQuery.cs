using MediatR;

namespace POS.Application.Modules.Suppliers.Queries.GetSuppliers;

public record GetSupplierByIdQuery(Guid Id) : IRequest<SupplierDto?>;
public record GetAllSuppliersQuery : IRequest<IReadOnlyList<SupplierDto>>;
public record SupplierDto(Guid Id, string Name, string? TaxNumber, string? Phone, string? Email,
    int PaymentTermsDays, decimal OutstandingBalance, bool IsActive);
