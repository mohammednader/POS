using MediatR;
using POS.Domain.Entities.Finance;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.QRReceiving.Queries.GetActiveQRSessions;

public class GetActiveQRSessionsQueryHandler(IGenericRepository<QRReceivingSession> repo)
    : IRequestHandler<GetActiveQRSessionsQuery, IReadOnlyList<QRSessionDto>>
{
    public async Task<IReadOnlyList<QRSessionDto>> Handle(GetActiveQRSessionsQuery request, CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        var sessions = await repo.FindAsync(s => !s.IsUsed && s.ExpiresAt > now, ct);
        return sessions.Select(s => new QRSessionDto(
            s.Id, s.QrCode, s.LinkedGrnId, s.SenderSignature, s.ExpiresAt,
            s.IsUsed, s.IsExpired, s.ReceivedBy, s.ReceivedAt, s.HasDiscrepancy)).ToList();
    }
}
