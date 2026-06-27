using POS.Domain.Common;
namespace POS.Domain.Entities.Purchases;
public class Supplier : AuditableEntity
{
    public string Name { get; private set; } = string.Empty;
    public string? TaxNumber { get; private set; }
    public string? CommercialRegistration { get; private set; }
    public string? Phone { get; private set; }
    public string? Email { get; private set; }
    public int PaymentTermsDays { get; private set; }
    public decimal OutstandingBalance { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Supplier() { }
    public static Supplier Create(string name, string? taxNumber = null, int paymentTermsDays = 0)
        => new() { Name = name, TaxNumber = taxNumber, PaymentTermsDays = paymentTermsDays, CreatedAt = DateTime.UtcNow };

    public void AddBalance(decimal amount) { OutstandingBalance += amount; UpdatedAt = DateTime.UtcNow; }
    public void ReduceBalance(decimal amount) { OutstandingBalance -= amount; UpdatedAt = DateTime.UtcNow; }
}
