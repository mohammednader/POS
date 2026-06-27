using MediatR;
using POS.Domain.Entities.Finance;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.QRReceiving.Commands.ScanAndConfirmQR;

public class ScanAndConfirmQRCommandHandler(IGenericRepository<QRReceivingSession> repo, IUnitOfWork uow)
    : IRequestHandler<ScanAndConfirmQRCommand, Guid>
{
    public async Task<Guid> Handle(ScanAndConfirmQRCommand request, CancellationToken ct)
    {
        var sessions = await repo.FindAsync(s => s.QrCode == request.QrCode, ct);
        var session = sessions.FirstOrDefault()
            ?? throw new KeyNotFoundException($"QR session with code '{request.QrCode}' not found.");

        if (session.IsUsed)
            throw new InvalidOperationException("QR code has already been used.");
        if (session.IsExpired || DateTime.UtcNow > session.ExpiresAt)
        {
            session.Expire();
            await repo.UpdateAsync(session, ct);
            await uow.SaveChangesAsync(ct);
            throw new InvalidOperationException("QR code has expired.");
        }

        session.Confirm(request.ReceivedBy, request.HasDiscrepancy, request.DiscrepancyNotes);
        await repo.UpdateAsync(session, ct);
        await uow.SaveChangesAsync(ct);
        return session.Id;
    }
}
