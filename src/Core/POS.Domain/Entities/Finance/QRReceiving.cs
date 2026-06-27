using POS.Domain.Common;
namespace POS.Domain.Entities.Finance;
public class QRReceivingSession : AuditableEntity
{
    public string QrCode { get; private set; } = string.Empty;
    public Guid? LinkedGrnId { get; private set; }
    public Guid? LinkedTransferId { get; private set; }
    public string SenderSignature { get; private set; } = string.Empty;
    public bool IsUsed { get; private set; }
    public bool IsExpired { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public string? ReceivedBy { get; private set; }
    public DateTime? ReceivedAt { get; private set; }
    public bool HasDiscrepancy { get; private set; }
    public string? DiscrepancyNotes { get; private set; }

    private QRReceivingSession() { }
    public static QRReceivingSession Create(string qrCode, string senderSignature,
        Guid? linkedGrnId = null, int expiryMinutes = 60)
        => new()
        {
            QrCode = qrCode, SenderSignature = senderSignature, LinkedGrnId = linkedGrnId,
            ExpiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes), CreatedAt = DateTime.UtcNow
        };

    public void Confirm(string receivedBy, bool hasDiscrepancy = false, string? notes = null)
    {
        IsUsed = true;
        ReceivedBy = receivedBy;
        ReceivedAt = DateTime.UtcNow;
        HasDiscrepancy = hasDiscrepancy;
        DiscrepancyNotes = notes;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Expire() { IsExpired = true; UpdatedAt = DateTime.UtcNow; }
}
