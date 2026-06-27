using POS.Domain.Common;
using POS.Domain.Enums;
namespace POS.Domain.Entities.Inventory;
public class GoodsIssueNote : AuditableEntity
{
    public string GinNumber { get; private set; } = string.Empty;
    public GINSourceType SourceType { get; private set; }
    public Guid WarehouseId { get; private set; }
    public Guid? ReferenceDocumentId { get; private set; }
    public string ReasonCode { get; private set; } = string.Empty;
    public bool IsConfirmed { get; private set; }

    private readonly List<GoodsIssueNoteLine> _lines = new();
    public IReadOnlyList<GoodsIssueNoteLine> Lines => _lines.AsReadOnly();

    private GoodsIssueNote() { }
    public static GoodsIssueNote Create(string ginNumber, GINSourceType sourceType,
        Guid warehouseId, string reasonCode, Guid? refDocId = null)
        => new()
        {
            GinNumber = ginNumber, SourceType = sourceType, WarehouseId = warehouseId,
            ReasonCode = reasonCode, ReferenceDocumentId = refDocId, CreatedAt = DateTime.UtcNow
        };

    public void AddLine(Guid productId, decimal quantity, decimal unitCost)
        => _lines.Add(GoodsIssueNoteLine.Create(Id, productId, quantity, unitCost));

    public void Confirm() { IsConfirmed = true; UpdatedAt = DateTime.UtcNow; }
}
