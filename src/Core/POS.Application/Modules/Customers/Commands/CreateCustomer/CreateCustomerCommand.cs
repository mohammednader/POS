using MediatR;

namespace POS.Application.Modules.Customers.Commands.CreateCustomer;

public record CreateCustomerCommand(string Name, string? Phone = null, string? Email = null, string? TaxNumber = null) : IRequest<Guid>;
