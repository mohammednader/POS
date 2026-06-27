using POS.Domain.Common;
namespace POS.Domain.Entities.Inventory;
public class Product : AuditableEntity
{
    public string Sku { get; private set; } = string.Empty;
    public string Barcode { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string NameAr { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public Guid CategoryId { get; private set; }
    public string UnitOfMeasure { get; private set; } = "PCS";
    public decimal CostPrice { get; private set; }
    public decimal SellingPrice { get; private set; }
    public decimal TaxRate { get; private set; } = 0.15m;
    public bool IsActive { get; private set; } = true;
    public bool HasRecipe { get; private set; }
    public decimal ReorderPoint { get; private set; }
    public decimal MinStock { get; private set; }
    public decimal MaxStock { get; private set; }
    public Guid? PreferredSupplierId { get; private set; }
    public string? ImageUrl { get; private set; }

    private readonly List<ProductRecipeLine> _recipeLines = new();
    public IReadOnlyList<ProductRecipeLine> RecipeLines => _recipeLines.AsReadOnly();

    private Product() { }

    public static Product Create(string sku, string barcode, string name, string nameAr,
        Guid categoryId, decimal costPrice, decimal sellingPrice, string uom = "PCS")
        => new()
        {
            Sku = sku, Barcode = barcode, Name = name, NameAr = nameAr,
            CategoryId = categoryId, CostPrice = costPrice, SellingPrice = sellingPrice,
            UnitOfMeasure = uom, CreatedAt = DateTime.UtcNow
        };

    public void UpdatePrice(decimal newSellingPrice) { SellingPrice = newSellingPrice; UpdatedAt = DateTime.UtcNow; }
    public void UpdateCost(decimal newCostPrice) { CostPrice = newCostPrice; UpdatedAt = DateTime.UtcNow; }
    public void Deactivate() { IsActive = false; UpdatedAt = DateTime.UtcNow; }
    public void Activate() { IsActive = true; UpdatedAt = DateTime.UtcNow; }
    public void SetReorderLevels(decimal reorderPoint, decimal min, decimal max)
    {
        ReorderPoint = reorderPoint; MinStock = min; MaxStock = max;
        UpdatedAt = DateTime.UtcNow;
    }
}
