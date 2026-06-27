using MediatR;
using POS.Domain.Entities.Customers;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Customers.Queries.GetCustomers;

public class GetCustomerByIdQueryHandler(IGenericRepository<Customer> repo)
    : IRequestHandler<GetCustomerByIdQuery, CustomerDto?>
{
    public async Task<CustomerDto?> Handle(GetCustomerByIdQuery request, CancellationToken ct)
    {
        var c = await repo.GetByIdAsync(request.Id, ct);
        return c is null ? null : new CustomerDto(c.Id, c.Name, c.Phone, c.Email, c.TaxNumber, c.CustomerTier, c.CreditBalance);
    }
}

public class GetAllCustomersQueryHandler(IGenericRepository<Customer> repo)
    : IRequestHandler<GetAllCustomersQuery, IReadOnlyList<CustomerDto>>
{
    public async Task<IReadOnlyList<CustomerDto>> Handle(GetAllCustomersQuery request, CancellationToken ct)
    {
        var list = await repo.GetAllAsync(ct);
        return list.Select(c => new CustomerDto(c.Id, c.Name, c.Phone, c.Email, c.TaxNumber, c.CustomerTier, c.CreditBalance)).ToList();
    }
}

public class SearchCustomersQueryHandler(IGenericRepository<Customer> repo)
    : IRequestHandler<SearchCustomersQuery, IReadOnlyList<CustomerDto>>
{
    public async Task<IReadOnlyList<CustomerDto>> Handle(SearchCustomersQuery request, CancellationToken ct)
    {
        var term = request.SearchTerm?.ToLower() ?? "";
        var list = await repo.FindAsync(c => c.Name.ToLower().Contains(term) || (c.Phone != null && c.Phone.Contains(term)), ct);
        return list.Select(c => new CustomerDto(c.Id, c.Name, c.Phone, c.Email, c.TaxNumber, c.CustomerTier, c.CreditBalance)).ToList();
    }
}
