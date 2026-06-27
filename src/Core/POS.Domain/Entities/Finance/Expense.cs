using POS.Domain.Common;
using POS.Domain.Enums;
namespace POS.Domain.Entities.Finance;
public class Expense : AuditableEntity
{
    public string Category { get; private set; } = string.Empty;
    public string? CostCenter { get; private set; }
    public decimal Amount { get; private set; }
    public PaymentMethod PaymentMethod { get; private set; }
    public string? AttachmentUrl { get; private set; }
    public string? Notes { get; private set; }
    public DateTime ExpenseDate { get; private set; }
    public bool RequiresPaymentOrder { get; private set; }

    private Expense() { }
    public static Expense Create(string category, decimal amount, PaymentMethod method,
        DateTime date, string? costCenter = null, string? notes = null)
        => new()
        {
            Category = category, Amount = amount, PaymentMethod = method,
            ExpenseDate = date, CostCenter = costCenter, Notes = notes, CreatedAt = DateTime.UtcNow
        };
}
