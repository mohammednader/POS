using MediatR;
using POS.Domain.Enums;

namespace POS.Application.Modules.Invoices.Queries.GetInvoices;

public record GetInvoiceByIdQuery(Guid Id) : IRequest<InvoiceDto?>;
public record GetInvoicesByDateRangeQuery(DateTime FromDate, DateTime ToDate, InvoiceType? Type = null, InvoiceStatus? Status = null)
    : IRequest<IReadOnlyList<InvoiceSummaryDto>>;
public record GetInvoicesByCustomerQuery(Guid CustomerId) : IRequest<IReadOnlyList<InvoiceSummaryDto>>;

public record InvoiceDto(
    Guid Id, string InvoiceNumber, string InvoiceType, string Status,
    Guid? OrderId, Guid? CustomerId, DateTime IssueDate,
    decimal SubTotal, decimal TaxAmount, decimal TotalAmount, string Currency,
    string? QrCode, string? EInvoiceUuid, bool IsReportedToAuthority, Guid? LinkedInvoiceId,
    List<InvoiceLineDto> Lines);

public record InvoiceLineDto(
    Guid Id, Guid ProductId, string Description, decimal Quantity, decimal UnitPrice,
    decimal TaxRate, decimal LineTotal, decimal TaxAmount);

public record InvoiceSummaryDto(
    Guid Id, string InvoiceNumber, string InvoiceType, string Status,
    DateTime IssueDate, decimal TotalAmount, bool IsReportedToAuthority);
