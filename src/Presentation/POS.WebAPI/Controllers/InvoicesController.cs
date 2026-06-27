using MediatR;
using Microsoft.AspNetCore.Mvc;
using POS.Application.Modules.Invoices.Commands.CreateCreditNote;
using POS.Application.Modules.Invoices.Commands.CreateDebitNote;
using POS.Application.Modules.Invoices.Commands.CreateStandardB2BInvoice;
using POS.Application.Modules.Invoices.Commands.ReportInvoiceToAuthority;
using POS.Application.Modules.Invoices.Queries.GetInvoices;
using POS.Domain.Enums;

namespace POS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoicesController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetInvoiceByIdQuery(id), ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetByDateRange(
        [FromQuery] DateTime from,
        [FromQuery] DateTime to,
        [FromQuery] InvoiceType? type,
        [FromQuery] InvoiceStatus? status,
        CancellationToken ct)
        => Ok(await mediator.Send(new GetInvoicesByDateRangeQuery(from, to, type, status), ct));

    [HttpGet("by-customer/{customerId:guid}")]
    public async Task<IActionResult> GetByCustomer(Guid customerId, CancellationToken ct)
        => Ok(await mediator.Send(new GetInvoicesByCustomerQuery(customerId), ct));

    [HttpPost("b2b")]
    public async Task<IActionResult> CreateB2B([FromBody] CreateStandardB2BInvoiceCommand cmd, CancellationToken ct)
        => Ok(new { id = await mediator.Send(cmd, ct) });

    [HttpPost("credit-note")]
    public async Task<IActionResult> CreateCreditNote([FromBody] CreateCreditNoteCommand cmd, CancellationToken ct)
        => Ok(new { id = await mediator.Send(cmd, ct) });

    [HttpPost("debit-note")]
    public async Task<IActionResult> CreateDebitNote([FromBody] CreateDebitNoteCommand cmd, CancellationToken ct)
        => Ok(new { id = await mediator.Send(cmd, ct) });

    [HttpPost("{id:guid}/report")]
    public async Task<IActionResult> Report(Guid id, [FromBody] ReportInvoiceRequest req, CancellationToken ct)
    {
        await mediator.Send(new ReportInvoiceToAuthorityCommand(id, req.ComplianceProfile), ct);
        return NoContent();
    }
}

public record ReportInvoiceRequest(string ComplianceProfile);
