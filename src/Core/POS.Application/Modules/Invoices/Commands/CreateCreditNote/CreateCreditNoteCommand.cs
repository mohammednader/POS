using MediatR;
namespace POS.Application.Modules.Invoices.Commands.CreateCreditNote;
public record CreateCreditNoteLineDto(
    Guid ProductId,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    decimal TaxRate);

public record CreateCreditNoteCommand(
    Guid OriginalInvoiceId,
    string Reason,
    List<CreateCreditNoteLineDto> Lines
) : IRequest<Guid>;
