using POS.Domain.Common;
using POS.Domain.Enums;
namespace POS.Domain.Entities.Sales;
public class Payment : BaseEntity
{
    public Guid OrderId { get; private set; }
    public PaymentMethod Method { get; private set; }
    public decimal Amount { get; private set; }
    public string? Reference { get; private set; }
    public DateTime PaidAt { get; private set; }

    private Payment() { }
    public static Payment Create(Guid orderId, PaymentMethod method, decimal amount, string? reference = null)
        => new() { OrderId = orderId, Method = method, Amount = amount, Reference = reference, PaidAt = DateTime.UtcNow };
}
