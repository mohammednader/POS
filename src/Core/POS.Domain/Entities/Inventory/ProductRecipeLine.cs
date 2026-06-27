using POS.Domain.Common;
namespace POS.Domain.Entities.Inventory;
public class ProductRecipeLine : BaseEntity
{
    public Guid ProductId { get; private set; }
    public Guid IngredientProductId { get; private set; }
    public decimal Quantity { get; private set; }
    public string UnitOfMeasure { get; private set; } = string.Empty;

    private ProductRecipeLine() { }
    public static ProductRecipeLine Create(Guid productId, Guid ingredientId, decimal qty, string uom)
        => new() { ProductId = productId, IngredientProductId = ingredientId, Quantity = qty, UnitOfMeasure = uom };
}
