using MediatR;
using POS.Domain.Entities.Customers;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Customers.Commands.CreateCustomer;

public class CreateCustomerCommandHandler(IGenericRepository<Customer> repo, IUnitOfWork uow)
    : IRequestHandler<CreateCustomerCommand, Guid>
{
    public async Task<Guid> Handle(CreateCustomerCommand request, CancellationToken ct)
    {
        var customer = Customer.Create(request.Name, request.Phone, request.Email, request.TaxNumber);
        await repo.AddAsync(customer, ct);
        await uow.SaveChangesAsync(ct);
        return customer.Id;
    }
}
