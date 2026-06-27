using MediatR;

namespace POS.Application.Modules.Suppliers.Commands.CreateSupplier;

public record CreateSupplierCommand(string Name, string? TaxNumber = null, int PaymentTermsDays = 0) : IRequest<Guid>;
