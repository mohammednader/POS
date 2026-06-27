using POS.Domain.Common;
using POS.Domain.Enums;
namespace POS.Domain.Entities.Inventory;
public class Warehouse : AuditableEntity
{
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public WarehouseType Type { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Warehouse() { }
    public static Warehouse Create(string code, string name, WarehouseType type)
        => new() { Code = code, Name = name, Type = type, CreatedAt = DateTime.UtcNow };
}
