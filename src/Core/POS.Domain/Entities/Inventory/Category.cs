using POS.Domain.Common;
namespace POS.Domain.Entities.Inventory;
public class Category : AuditableEntity
{
    public string Name { get; private set; } = string.Empty;
    public string NameAr { get; private set; } = string.Empty;
    public Guid? ParentCategoryId { get; private set; }

    private Category() { }
    public static Category Create(string name, string nameAr, Guid? parentId = null)
        => new() { Name = name, NameAr = nameAr, ParentCategoryId = parentId, CreatedAt = DateTime.UtcNow };
}
