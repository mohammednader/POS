using MediatR;
using POS.Domain.Entities.Finance;
using POS.Domain.Enums;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Invoices.Commands.CreateDebitNote;

public class CreateDebitNoteCommandHandler(IGenericRepository<Invoice> repo, IUnitOfWork uow)
    : IRequestHandler<CreateDebitNoteCommand, Guid>
{
    public async Task<Guid> Handle(CreateDebitNoteCommand request, CancellationToken ct)
    {
        var original = await repo.GetByIdAsync(request.OriginalInvoiceId, ct)
            ?? throw new KeyNotFoundException($"Original invoice {request.OriginalInvoiceId} not found.");

        var number = $"DN-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}";
        var debitNote = Invoice.Create(number, InvoiceType.DebitNote, original.OrderId, original.CustomerId);

        foreach (var line in request.Lines)
            debitNote.AddLine(line.ProductId, line.Description, line.Quantity, line.UnitPrice, line.TaxRate);

        var qr = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes($"{number}|REF:{original.InvoiceNumber}|{request.Reason}"));
        debitNote.Issue(qr, Guid.NewGuid().ToString());

        await repo.AddAsync(debitNote, ct);
        await uow.SaveChangesAsync(ct);
        return debitNote.Id;
    }
}
