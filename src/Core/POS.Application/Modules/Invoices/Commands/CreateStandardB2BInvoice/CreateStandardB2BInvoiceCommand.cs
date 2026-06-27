using MediatR;
namespace POS.Application.Modules.Invoices.Commands.CreateStandardB2BInvoice;
public record CreateStandardB2BInvoiceLineDto(
    Guid ProductId,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    decimal TaxRate);

public record CreateStandardB2BInvoiceCommand(
    Guid CustomerId,
    List<CreateStandardB2BInvoiceLineDto> Lines
) : IRequest<Guid>;
