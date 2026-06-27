using MediatR;
using POS.Domain.Entities.Finance;
using POS.Domain.Enums;
using POS.Domain.Interfaces.Repositories;
namespace POS.Application.Modules.Invoices.Commands.CreateStandardB2BInvoice;
public class CreateStandardB2BInvoiceCommandHandler(
    IGenericRepository<Invoice> invoiceRepo,
    IUnitOfWork uow)
    : IRequestHandler<CreateStandardB2BInvoiceCommand, Guid>
{
    public async Task<Guid> Handle(CreateStandardB2BInvoiceCommand request, CancellationToken ct)
    {
        var invoiceNumber = $"INV-B2B-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}";
        var invoice = Invoice.Create(invoiceNumber, InvoiceType.StandardB2B, customerId: request.CustomerId);

        foreach (var line in request.Lines)
            invoice.AddLine(line.ProductId, line.Description, line.Quantity, line.UnitPrice, line.TaxRate);

        // QR placeholder — real ZATCA TLV encoding is a pluggable adapter responsibility.
        var qrCode = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(invoiceNumber));
        invoice.Issue(qrCode, Guid.NewGuid().ToString());

        await invoiceRepo.AddAsync(invoice, ct);
        await uow.SaveChangesAsync(ct);
        return invoice.Id;
    }
}
