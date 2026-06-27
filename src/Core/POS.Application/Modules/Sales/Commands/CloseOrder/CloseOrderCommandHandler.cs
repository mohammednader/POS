using MediatR;
using POS.Domain.Entities.Finance;
using POS.Domain.Entities.Sales;
using POS.Domain.Enums;
using POS.Domain.Interfaces.Repositories;
namespace POS.Application.Modules.Sales.Commands.CloseOrder;
public class CloseOrderCommandHandler(
    IGenericRepository<Order> orderRepo,
    IGenericRepository<Invoice> invoiceRepo,
    IUnitOfWork uow)
    : IRequestHandler<CloseOrderCommand, Guid>
{
    public async Task<Guid> Handle(CloseOrderCommand request, CancellationToken ct)
    {
        var order = await orderRepo.GetByIdAsync(request.OrderId, ct)
            ?? throw new KeyNotFoundException($"Order {request.OrderId} not found.");

        var invoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}";
        var invoice = Invoice.Create(invoiceNumber, InvoiceType.SimplifiedB2C, order.Id, order.CustomerId);

        foreach (var line in order.Lines)
            invoice.AddLine(line.ProductId, line.ProductName, line.Quantity, line.UnitPrice, line.TaxRate);

        var qrCode = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(invoiceNumber));
        invoice.Issue(qrCode);

        await invoiceRepo.AddAsync(invoice, ct);
        order.Close(invoice.Id);
        await orderRepo.UpdateAsync(order, ct);
        await uow.SaveChangesAsync(ct);
        return invoice.Id;
    }
}
