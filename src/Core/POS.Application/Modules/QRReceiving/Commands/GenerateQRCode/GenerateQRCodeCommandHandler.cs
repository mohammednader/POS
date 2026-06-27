using MediatR;
using POS.Domain.Entities.Finance;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.QRReceiving.Commands.GenerateQRCode;

public class GenerateQRCodeCommandHandler(IGenericRepository<QRReceivingSession> repo, IUnitOfWork uow)
    : IRequestHandler<GenerateQRCodeCommand, GenerateQRCodeResult>
{
    public async Task<GenerateQRCodeResult> Handle(GenerateQRCodeCommand request, CancellationToken ct)
    {
        var qrCode = $"QR-{Guid.NewGuid()}";
        var session = QRReceivingSession.Create(qrCode, request.SenderSignature,
            request.LinkedGrnId, request.ExpiryMinutes);
        await repo.AddAsync(session, ct);
        await uow.SaveChangesAsync(ct);
        return new GenerateQRCodeResult(session.Id, qrCode, session.ExpiresAt);
    }
}
