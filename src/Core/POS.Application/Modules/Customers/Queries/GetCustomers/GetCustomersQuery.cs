using MediatR;

namespace POS.Application.Modules.Customers.Queries.GetCustomers;

public record GetCustomerByIdQuery(Guid Id) : IRequest<CustomerDto?>;
public record GetAllCustomersQuery : IRequest<IReadOnlyList<CustomerDto>>;
public record SearchCustomersQuery(string SearchTerm) : IRequest<IReadOnlyList<CustomerDto>>;
public record CustomerDto(Guid Id, string Name, string? Phone, string? Email, string? TaxNumber, string CustomerTier, decimal CreditBalance);
