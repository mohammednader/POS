using MediatR;

namespace POS.Application.Modules.Invoices.Commands.CreateDebitNote;

public record CreateDebitNoteCommand(
    Guid OriginalInvoiceId,
    string Reason,
    List<DebitNoteLineDto> Lines) : IRequest<Guid>;

public record DebitNoteLineDto(Guid ProductId, string Description, decimal Quantity, decimal UnitPrice, decimal TaxRate);
