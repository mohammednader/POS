using POS.Domain.Common;
namespace POS.Domain.Entities.Inventory;
public class GoodsReceiptNoteLine : BaseEntity
{
    public Guid GrnId { get; private set; }
    public Guid ProductId { get; private set; }
    public decimal OrderedQuantity { get; private set; }
    public decimal ReceivedQuantity { get; private set; }
    public decimal UnitCost { get; private set; }
    public string? Notes { get; private set; }

    private GoodsReceiptNoteLine() { }
    public static GoodsReceiptNoteLine Create(Guid grnId, Guid productId, decimal orderedQty,
        decimal receivedQty, decimal unitCost, string? notes)
        => new()
        {
            GrnId = grnId, ProductId = productId, OrderedQuantity = orderedQty,
            ReceivedQuantity = receivedQty, UnitCost = unitCost, Notes = notes
        };
}
