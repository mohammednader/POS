using POS.Domain.Common;
namespace POS.Domain.Entities.Finance;
public class InvoiceLine : BaseEntity
{
    public Guid InvoiceId { get; private set; }
    public Guid ProductId { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public decimal Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal TaxRate { get; private set; }
    public decimal LineTotal => Quantity * UnitPrice;
    public decimal TaxAmount => LineTotal * TaxRate;

    private InvoiceLine() { }
    public static InvoiceLine Create(Guid invoiceId, Guid productId, string description,
        decimal qty, decimal unitPrice, decimal taxRate)
        => new()
        {
            InvoiceId = invoiceId, ProductId = productId, Description = description,
            Quantity = qty, UnitPrice = unitPrice, TaxRate = taxRate
        };
}
