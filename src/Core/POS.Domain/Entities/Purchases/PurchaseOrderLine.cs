using POS.Domain.Common;
namespace POS.Domain.Entities.Purchases;
public class PurchaseOrderLine : BaseEntity
{
    public Guid PurchaseOrderId { get; private set; }
    public Guid ProductId { get; private set; }
    public decimal Quantity { get; private set; }
    public decimal UnitCost { get; private set; }
    public decimal ReceivedQuantity { get; private set; }
    public decimal TotalCost => Quantity * UnitCost;

    private PurchaseOrderLine() { }
    public static PurchaseOrderLine Create(Guid poId, Guid productId, decimal qty, decimal unitCost)
        => new() { PurchaseOrderId = poId, ProductId = productId, Quantity = qty, UnitCost = unitCost };

    public void RecordReceipt(decimal qty) => ReceivedQuantity += qty;
}
