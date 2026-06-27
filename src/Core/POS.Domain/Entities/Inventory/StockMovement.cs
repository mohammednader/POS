using POS.Domain.Common;
using POS.Domain.Enums;
namespace POS.Domain.Entities.Inventory;
public class StockMovement : BaseEntity
{
    public Guid ProductId { get; private set; }
    public Guid WarehouseId { get; private set; }
    public StockMovementType MovementType { get; private set; }
    public decimal Quantity { get; private set; }
    public decimal UnitCost { get; private set; }
    public string? ReferenceDocumentType { get; private set; }
    public Guid? ReferenceDocumentId { get; private set; }
    public string? ReasonCode { get; private set; }
    public string? Notes { get; private set; }
    public DateTime MovedAt { get; private set; }
    public string MovedBy { get; private set; } = string.Empty;

    private StockMovement() { }

    public static StockMovement Create(Guid productId, Guid warehouseId, StockMovementType type,
        decimal quantity, decimal unitCost, string movedBy,
        string? refDocType = null, Guid? refDocId = null, string? reasonCode = null)
        => new()
        {
            ProductId = productId, WarehouseId = warehouseId, MovementType = type,
            Quantity = quantity, UnitCost = unitCost, MovedBy = movedBy,
            ReferenceDocumentType = refDocType, ReferenceDocumentId = refDocId,
            ReasonCode = reasonCode, MovedAt = DateTime.UtcNow
        };
}
