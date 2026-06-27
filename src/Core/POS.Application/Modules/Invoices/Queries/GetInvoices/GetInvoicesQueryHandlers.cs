using MediatR;
using POS.Domain.Entities.Finance;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Invoices.Queries.GetInvoices;

internal static class InvoiceMapper
{
    public static InvoiceDto ToDto(Invoice i) =>
        new(i.Id, i.InvoiceNumber, i.InvoiceType.ToString(), i.Status.ToString(),
            i.OrderId, i.CustomerId, i.IssueDate, i.SubTotal, i.TaxAmount, i.TotalAmount, i.Currency,
            i.QrCode, i.EInvoiceUuid, i.IsReportedToAuthority, i.LinkedInvoiceId,
            i.Lines.Select(l => new InvoiceLineDto(l.Id, l.ProductId, l.Description,
                l.Quantity, l.UnitPrice, l.TaxRate, l.LineTotal, l.TaxAmount)).ToList());

    public static InvoiceSummaryDto ToSummary(Invoice i) =>
        new(i.Id, i.InvoiceNumber, i.InvoiceType.ToString(), i.Status.ToString(),
            i.IssueDate, i.TotalAmount, i.IsReportedToAuthority);
}

public class GetInvoiceByIdQueryHandler(IGenericRepository<Invoice> repo)
    : IRequestHandler<GetInvoiceByIdQuery, InvoiceDto?>
{
    public async Task<InvoiceDto?> Handle(GetInvoiceByIdQuery request, CancellationToken ct)
    {
        var inv = await repo.GetByIdAsync(request.Id, ct);
        return inv is null ? null : InvoiceMapper.ToDto(inv);
    }
}

public class GetInvoicesByDateRangeQueryHandler(IGenericRepository<Invoice> repo)
    : IRequestHandler<GetInvoicesByDateRangeQuery, IReadOnlyList<InvoiceSummaryDto>>
{
    public async Task<IReadOnlyList<InvoiceSummaryDto>> Handle(GetInvoicesByDateRangeQuery request, CancellationToken ct)
    {
        var list = await repo.FindAsync(i =>
            i.IssueDate >= request.FromDate && i.IssueDate <= request.ToDate &&
            (request.Type == null || i.InvoiceType == request.Type) &&
            (request.Status == null || i.Status == request.Status), ct);
        return list.OrderByDescending(i => i.IssueDate).Select(InvoiceMapper.ToSummary).ToList();
    }
}

public class GetInvoicesByCustomerQueryHandler(IGenericRepository<Invoice> repo)
    : IRequestHandler<GetInvoicesByCustomerQuery, IReadOnlyList<InvoiceSummaryDto>>
{
    public async Task<IReadOnlyList<InvoiceSummaryDto>> Handle(GetInvoicesByCustomerQuery request, CancellationToken ct)
    {
        var list = await repo.FindAsync(i => i.CustomerId == request.CustomerId, ct);
        return list.OrderByDescending(i => i.IssueDate).Select(InvoiceMapper.ToSummary).ToList();
    }
}
