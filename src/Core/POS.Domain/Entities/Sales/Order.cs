using POS.Domain.Common;
using POS.Domain.Enums;
namespace POS.Domain.Entities.Sales;
public class Order : AuditableEntity
{
    public string OrderNumber { get; private set; } = string.Empty;
    public Guid ShiftSessionId { get; private set; }
    public Guid WarehouseId { get; private set; }
    public Guid? CustomerId { get; private set; }
    public OrderStatus Status { get; private set; } = OrderStatus.Open;
    public string SalesChannel { get; private set; } = "WalkIn";
    public string? TableReference { get; private set; }
    public decimal SubTotal { get; private set; }
    public decimal DiscountAmount { get; private set; }
    public decimal TaxAmount { get; private set; }
    public decimal TotalAmount { get; private set; }
    public string? VoidReason { get; private set; }
    public Guid? InvoiceId { get; private set; }

    private readonly List<OrderLine> _lines = new();
    public IReadOnlyList<OrderLine> Lines => _lines.AsReadOnly();

    private readonly List<Payment> _payments = new();
    public IReadOnlyList<Payment> Payments => _payments.AsReadOnly();

    private Order() { }

    public static Order Create(string orderNumber, Guid shiftId, Guid warehouseId,
        string channel = "WalkIn", Guid? customerId = null)
        => new()
        {
            OrderNumber = orderNumber, ShiftSessionId = shiftId, WarehouseId = warehouseId,
            SalesChannel = channel, CustomerId = customerId, CreatedAt = DateTime.UtcNow
        };

    public void AddLine(Guid productId, string productName, decimal qty, decimal unitPrice,
        decimal taxRate, decimal discountAmount = 0)
    {
        var line = OrderLine.Create(Id, productId, productName, qty, unitPrice, taxRate, discountAmount);
        _lines.Add(line);
        RecalculateTotals();
    }

    public void RemoveLine(Guid lineId)
    {
        var line = _lines.FirstOrDefault(l => l.Id == lineId);
        if (line != null) { _lines.Remove(line); RecalculateTotals(); }
    }

    public void AddPayment(PaymentMethod method, decimal amount, string? reference = null)
        => _payments.Add(Payment.Create(Id, method, amount, reference));

    public void Hold() { Status = OrderStatus.Held; UpdatedAt = DateTime.UtcNow; }

    public void Close(Guid invoiceId)
    {
        Status = OrderStatus.Closed;
        InvoiceId = invoiceId;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Void(string reason)
    {
        Status = OrderStatus.Voided;
        VoidReason = reason;
        UpdatedAt = DateTime.UtcNow;
    }

    private void RecalculateTotals()
    {
        SubTotal = _lines.Sum(l => l.LineTotal);
        DiscountAmount = _lines.Sum(l => l.DiscountAmount);
        TaxAmount = _lines.Sum(l => l.TaxAmount);
        TotalAmount = SubTotal - DiscountAmount + TaxAmount;
        UpdatedAt = DateTime.UtcNow;
    }
}
