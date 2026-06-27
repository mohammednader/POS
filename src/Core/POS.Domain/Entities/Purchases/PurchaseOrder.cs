using POS.Domain.Common;
using POS.Domain.Enums;
namespace POS.Domain.Entities.Purchases;
public class PurchaseOrder : AuditableEntity
{
    public string PoNumber { get; private set; } = string.Empty;
    public Guid SupplierId { get; private set; }
    public PurchaseOrderStatus Status { get; private set; } = PurchaseOrderStatus.Draft;
    public DateTime? ExpectedDeliveryDate { get; private set; }
    public string? Notes { get; private set; }
    public decimal TotalAmount { get; private set; }

    private readonly List<PurchaseOrderLine> _lines = new();
    public IReadOnlyList<PurchaseOrderLine> Lines => _lines.AsReadOnly();

    private PurchaseOrder() { }

    public static PurchaseOrder Create(string poNumber, Guid supplierId, DateTime? deliveryDate = null)
        => new() { PoNumber = poNumber, SupplierId = supplierId, ExpectedDeliveryDate = deliveryDate, CreatedAt = DateTime.UtcNow };

    public void AddLine(Guid productId, decimal qty, decimal unitCost)
    {
        _lines.Add(PurchaseOrderLine.Create(Id, productId, qty, unitCost));
        TotalAmount = _lines.Sum(l => l.Quantity * l.UnitCost);
        UpdatedAt = DateTime.UtcNow;
    }

    public void Submit() { Status = PurchaseOrderStatus.PendingApproval; UpdatedAt = DateTime.UtcNow; }
    public void Approve() { Status = PurchaseOrderStatus.Approved; UpdatedAt = DateTime.UtcNow; }
    public void MarkSent() { Status = PurchaseOrderStatus.Sent; UpdatedAt = DateTime.UtcNow; }
    public void MarkReceived() { Status = PurchaseOrderStatus.Received; UpdatedAt = DateTime.UtcNow; }
    public void Cancel() { Status = PurchaseOrderStatus.Cancelled; UpdatedAt = DateTime.UtcNow; }
}
