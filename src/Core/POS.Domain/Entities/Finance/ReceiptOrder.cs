using POS.Domain.Common;
using POS.Domain.Enums;
namespace POS.Domain.Entities.Finance;
public class ReceiptOrder : AuditableEntity
{
    public string RoNumber { get; private set; } = string.Empty;
    public string Payer { get; private set; } = string.Empty;
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = "SAR";
    public PaymentMethod PaymentMethod { get; private set; }
    public string? LinkedReference { get; private set; }
    public Guid? LinkedDocumentId { get; private set; }
    public ReceiptOrderStatus Status { get; private set; } = ReceiptOrderStatus.Draft;
    public string? VerifiedBy { get; private set; }

    private ReceiptOrder() { }
    public static ReceiptOrder Create(string roNumber, string payer, decimal amount,
        PaymentMethod method, string? linkedRef = null)
        => new()
        {
            RoNumber = roNumber, Payer = payer, Amount = amount,
            PaymentMethod = method, LinkedReference = linkedRef, CreatedAt = DateTime.UtcNow
        };

    public void Verify(string verifiedBy) { Status = ReceiptOrderStatus.Verified; VerifiedBy = verifiedBy; UpdatedAt = DateTime.UtcNow; }
    public void Post() { Status = ReceiptOrderStatus.Posted; UpdatedAt = DateTime.UtcNow; }
    public void Reconcile() { Status = ReceiptOrderStatus.Reconciled; UpdatedAt = DateTime.UtcNow; }
}
