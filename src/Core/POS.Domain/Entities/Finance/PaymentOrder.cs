using POS.Domain.Common;
using POS.Domain.Enums;
namespace POS.Domain.Entities.Finance;
public class PaymentOrder : AuditableEntity
{
    public string PoNumber { get; private set; } = string.Empty;
    public string Beneficiary { get; private set; } = string.Empty;
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = "SAR";
    public PaymentMethod PaymentMethod { get; private set; }
    public string? LinkedReference { get; private set; }
    public Guid? LinkedDocumentId { get; private set; }
    public PaymentOrderStatus Status { get; private set; } = PaymentOrderStatus.Draft;
    public string? ApprovedBy { get; private set; }
    public DateTime? ApprovedAt { get; private set; }
    public string? AttachmentUrl { get; private set; }

    private PaymentOrder() { }
    public static PaymentOrder Create(string poNumber, string beneficiary, decimal amount,
        PaymentMethod method, string? linkedRef = null)
        => new()
        {
            PoNumber = poNumber, Beneficiary = beneficiary, Amount = amount,
            PaymentMethod = method, LinkedReference = linkedRef, CreatedAt = DateTime.UtcNow
        };

    public void Submit() { Status = PaymentOrderStatus.PendingApproval; UpdatedAt = DateTime.UtcNow; }
    public void Approve(string approver) { Status = PaymentOrderStatus.Approved; ApprovedBy = approver; ApprovedAt = DateTime.UtcNow; UpdatedAt = DateTime.UtcNow; }
    public void MarkPaid() { Status = PaymentOrderStatus.Paid; UpdatedAt = DateTime.UtcNow; }
    public void Reconcile() { Status = PaymentOrderStatus.Reconciled; UpdatedAt = DateTime.UtcNow; }
}
