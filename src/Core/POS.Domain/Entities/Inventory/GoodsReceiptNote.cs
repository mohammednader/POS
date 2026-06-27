using POS.Domain.Common;
using POS.Domain.Enums;
namespace POS.Domain.Entities.Inventory;
public class GoodsReceiptNote : AuditableEntity
{
    public string GrnNumber { get; private set; } = string.Empty;
    public GRNSourceType SourceType { get; private set; }
    public Guid? LinkedPurchaseOrderId { get; private set; }
    public Guid WarehouseId { get; private set; }
    public string ReceivedBy { get; private set; } = string.Empty;
    public bool IsConfirmed { get; private set; }
    public DateTime? ConfirmedAt { get; private set; }

    private readonly List<GoodsReceiptNoteLine> _lines = new();
    public IReadOnlyList<GoodsReceiptNoteLine> Lines => _lines.AsReadOnly();

    private GoodsReceiptNote() { }

    public static GoodsReceiptNote Create(string grnNumber, GRNSourceType sourceType,
        Guid warehouseId, string receivedBy, Guid? linkedPoId = null)
        => new()
        {
            GrnNumber = grnNumber, SourceType = sourceType, WarehouseId = warehouseId,
            ReceivedBy = receivedBy, LinkedPurchaseOrderId = linkedPoId, CreatedAt = DateTime.UtcNow
        };

    public void AddLine(Guid productId, decimal orderedQty, decimal receivedQty, decimal unitCost, string? notes = null)
        => _lines.Add(GoodsReceiptNoteLine.Create(Id, productId, orderedQty, receivedQty, unitCost, notes));

    public void Confirm(string confirmedBy)
    {
        IsConfirmed = true;
        ConfirmedAt = DateTime.UtcNow;
        UpdatedBy = confirmedBy;
        UpdatedAt = DateTime.UtcNow;
    }
}
