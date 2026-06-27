using POS.Domain.Common;
namespace POS.Domain.Entities.Inventory;
public class GoodsIssueNoteLine : BaseEntity
{
    public Guid GinId { get; private set; }
    public Guid ProductId { get; private set; }
    public decimal Quantity { get; private set; }
    public decimal UnitCost { get; private set; }
    private GoodsIssueNoteLine() { }
    public static GoodsIssueNoteLine Create(Guid ginId, Guid productId, decimal qty, decimal unitCost)
        => new() { GinId = ginId, ProductId = productId, Quantity = qty, UnitCost = unitCost };
}
