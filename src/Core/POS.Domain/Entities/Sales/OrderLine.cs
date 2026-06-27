using POS.Domain.Common;
namespace POS.Domain.Entities.Sales;
public class OrderLine : BaseEntity
{
    public Guid OrderId { get; private set; }
    public Guid ProductId { get; private set; }
    public string ProductName { get; private set; } = string.Empty;
    public decimal Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal TaxRate { get; private set; }
    public decimal DiscountAmount { get; private set; }
    public decimal LineTotal => Quantity * UnitPrice;
    public decimal TaxAmount => (LineTotal - DiscountAmount) * TaxRate;

    private OrderLine() { }
    public static OrderLine Create(Guid orderId, Guid productId, string productName,
        decimal qty, decimal unitPrice, decimal taxRate, decimal discountAmount = 0)
        => new()
        {
            OrderId = orderId, ProductId = productId, ProductName = productName,
            Quantity = qty, UnitPrice = unitPrice, TaxRate = taxRate, DiscountAmount = discountAmount
        };
}
