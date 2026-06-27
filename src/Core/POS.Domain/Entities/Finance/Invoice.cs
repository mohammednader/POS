using POS.Domain.Common;
using POS.Domain.Enums;
namespace POS.Domain.Entities.Finance;
public class Invoice : AuditableEntity
{
    public string InvoiceNumber { get; private set; } = string.Empty;
    public InvoiceType InvoiceType { get; private set; }
    public InvoiceStatus Status { get; private set; } = InvoiceStatus.Draft;
    public Guid? OrderId { get; private set; }
    public Guid? CustomerId { get; private set; }
    public DateTime IssueDate { get; private set; }
    public decimal SubTotal { get; private set; }
    public decimal TaxAmount { get; private set; }
    public decimal TotalAmount { get; private set; }
    public string Currency { get; private set; } = "SAR";
    public string? QrCode { get; private set; }
    public string? EInvoiceUuid { get; private set; }
    public bool IsReportedToAuthority { get; private set; }
    public Guid? LinkedInvoiceId { get; private set; }

    private readonly List<InvoiceLine> _lines = new();
    public IReadOnlyList<InvoiceLine> Lines => _lines.AsReadOnly();

    private Invoice() { }

    public static Invoice Create(string invoiceNumber, InvoiceType type, Guid? orderId = null, Guid? customerId = null)
        => new()
        {
            InvoiceNumber = invoiceNumber, InvoiceType = type, OrderId = orderId,
            CustomerId = customerId, IssueDate = DateTime.UtcNow, CreatedAt = DateTime.UtcNow
        };

    public void AddLine(Guid productId, string description, decimal qty, decimal unitPrice, decimal taxRate)
    {
        _lines.Add(InvoiceLine.Create(Id, productId, description, qty, unitPrice, taxRate));
        RecalculateTotals();
    }

    public void Issue(string qrCode, string? uuid = null)
    {
        Status = InvoiceStatus.Issued;
        QrCode = qrCode;
        EInvoiceUuid = uuid;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkReported() { IsReportedToAuthority = true; Status = InvoiceStatus.Reported; UpdatedAt = DateTime.UtcNow; }

    private void RecalculateTotals()
    {
        SubTotal = _lines.Sum(l => l.LineTotal);
        TaxAmount = _lines.Sum(l => l.TaxAmount);
        TotalAmount = SubTotal + TaxAmount;
    }
}
