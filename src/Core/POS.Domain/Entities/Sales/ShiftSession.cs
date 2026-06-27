using POS.Domain.Common;
namespace POS.Domain.Entities.Sales;
public class ShiftSession : AuditableEntity
{
    public string CashierId { get; private set; } = string.Empty;
    public Guid WarehouseId { get; private set; }
    public decimal OpeningFloat { get; private set; }
    public decimal? ClosingCash { get; private set; }
    public decimal? ExpectedCash { get; private set; }
    public decimal? Variance { get; private set; }
    public bool IsClosed { get; private set; }
    public DateTime OpenedAt { get; private set; }
    public DateTime? ClosedAt { get; private set; }

    private ShiftSession() { }

    public static ShiftSession Open(string cashierId, Guid warehouseId, decimal openingFloat)
        => new() { CashierId = cashierId, WarehouseId = warehouseId, OpeningFloat = openingFloat, OpenedAt = DateTime.UtcNow, CreatedAt = DateTime.UtcNow };

    public void Close(decimal closingCash, decimal expectedCash)
    {
        ClosingCash = closingCash;
        ExpectedCash = expectedCash;
        Variance = closingCash - expectedCash;
        IsClosed = true;
        ClosedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }
}
