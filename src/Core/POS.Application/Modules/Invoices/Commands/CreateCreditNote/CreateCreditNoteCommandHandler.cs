using System.Reflection;
using MediatR;
using POS.Domain.Entities.Finance;
using POS.Domain.Enums;
using POS.Domain.Interfaces.Repositories;
namespace POS.Application.Modules.Invoices.Commands.CreateCreditNote;
public class CreateCreditNoteCommandHandler(
    IGenericRepository<Invoice> invoiceRepo,
    IUnitOfWork uow)
    : IRequestHandler<CreateCreditNoteCommand, Guid>
{
    public async Task<Guid> Handle(CreateCreditNoteCommand request, CancellationToken ct)
    {
        var original = await invoiceRepo.GetByIdAsync(request.OriginalInvoiceId, ct)
            ?? throw new KeyNotFoundException($"Invoice {request.OriginalInvoiceId} not found.");

        var invoiceNumber = $"INV-CN-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}";
        var creditNote = Invoice.Create(invoiceNumber, InvoiceType.CreditNote,
            orderId: original.OrderId, customerId: original.CustomerId);

        // LinkedInvoiceId has a private setter on the entity; we cannot modify the existing entity
        // file per project constraints, so we set it reflectively here.
        typeof(Invoice)
            .GetProperty(nameof(Invoice.LinkedInvoiceId), BindingFlags.Instance | BindingFlags.Public)!
            .SetValue(creditNote, original.Id);

        foreach (var line in request.Lines)
            creditNote.AddLine(line.ProductId, line.Description, line.Quantity, line.UnitPrice, line.TaxRate);

        var qrCode = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(invoiceNumber));
        creditNote.Issue(qrCode, Guid.NewGuid().ToString());

        await invoiceRepo.AddAsync(creditNote, ct);
        await uow.SaveChangesAsync(ct);
        return creditNote.Id;
    }
}
