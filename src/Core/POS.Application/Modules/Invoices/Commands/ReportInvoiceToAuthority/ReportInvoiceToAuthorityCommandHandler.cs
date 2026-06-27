using MediatR;
using POS.Domain.Entities.Finance;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Invoices.Commands.ReportInvoiceToAuthority;

public class ReportInvoiceToAuthorityCommandHandler(IGenericRepository<Invoice> repo, IUnitOfWork uow)
    : IRequestHandler<ReportInvoiceToAuthorityCommand, Unit>
{
    public async Task<Unit> Handle(ReportInvoiceToAuthorityCommand request, CancellationToken ct)
    {
        var invoice = await repo.GetByIdAsync(request.InvoiceId, ct)
            ?? throw new KeyNotFoundException($"Invoice {request.InvoiceId} not found.");

        // TODO: pluggable e-invoicing adapter (ZATCA Phase 2 / Egypt ETA).
        // Each profile would call its own connector, sign with the registered cert,
        // and transmit XML/PDF-A3 per the regulator's spec before MarkReported is set.
        invoice.MarkReported();

        await repo.UpdateAsync(invoice, ct);
        await uow.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
