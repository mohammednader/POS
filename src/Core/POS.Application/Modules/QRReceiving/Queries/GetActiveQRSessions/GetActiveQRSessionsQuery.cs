using MediatR;

namespace POS.Application.Modules.QRReceiving.Queries.GetActiveQRSessions;

public record GetActiveQRSessionsQuery : IRequest<IReadOnlyList<QRSessionDto>>;

public record QRSessionDto(
    Guid Id,
    string QrCode,
    Guid? LinkedGrnId,
    string SenderSignature,
    DateTime ExpiresAt,
    bool IsUsed,
    bool IsExpired,
    string? ReceivedBy,
    DateTime? ReceivedAt,
    bool HasDiscrepancy);
