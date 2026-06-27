using POS.Domain.Common;
namespace POS.Domain.Entities.Inventory;
public class StockBalance : BaseEntity
{
    public Guid ProductId { get; private set; }
    public Guid WarehouseId { get; private set; }
    public decimal QuantityOnHand { get; private set; }
    public decimal QuantityReserved { get; private set; }
    public decimal QuantityAvailable => QuantityOnHand - QuantityReserved;
    public decimal WeightedAverageCost { get; private set; }
    public DateTime LastUpdated { get; private set; }

    private StockBalance() { }

    public static StockBalance Create(Guid productId, Guid warehouseId)
        => new() { ProductId = productId, WarehouseId = warehouseId, LastUpdated = DateTime.UtcNow };

    public void Increase(decimal qty, decimal unitCost)
    {
        var totalCost = QuantityOnHand * WeightedAverageCost + qty * unitCost;
        QuantityOnHand += qty;
        WeightedAverageCost = QuantityOnHand > 0 ? totalCost / QuantityOnHand : unitCost;
        LastUpdated = DateTime.UtcNow;
    }

    public void Decrease(decimal qty)
    {
        if (qty > QuantityOnHand) throw new InvalidOperationException("Insufficient stock.");
        QuantityOnHand -= qty;
        LastUpdated = DateTime.UtcNow;
    }

    public void Reserve(decimal qty)
    {
        if (qty > QuantityAvailable) throw new InvalidOperationException("Insufficient available stock.");
        QuantityReserved += qty;
        LastUpdated = DateTime.UtcNow;
    }

    public void ReleaseReservation(decimal qty)
    {
        QuantityReserved = Math.Max(0, QuantityReserved - qty);
        LastUpdated = DateTime.UtcNow;
    }
}
