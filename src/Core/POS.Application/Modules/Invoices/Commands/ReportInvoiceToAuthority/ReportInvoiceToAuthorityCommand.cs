using MediatR;

namespace POS.Application.Modules.Invoices.Commands.ReportInvoiceToAuthority;

public record ReportInvoiceToAuthorityCommand(Guid InvoiceId, string ComplianceProfile) : IRequest<Unit>;
