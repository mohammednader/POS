using POS.Domain.Common;
namespace POS.Domain.Entities.Customers;
public class Customer : AuditableEntity
{
    public string Name { get; private set; } = string.Empty;
    public string? Phone { get; private set; }
    public string? Email { get; private set; }
    public string? TaxNumber { get; private set; }
    public string CustomerTier { get; private set; } = "Retail";
    public decimal CreditBalance { get; private set; }

    private Customer() { }

    public static Customer Create(string name, string? phone, string? email, string? taxNumber = null)
        => new() { Name = name, Phone = phone, Email = email, TaxNumber = taxNumber, CreatedAt = DateTime.UtcNow };
}
