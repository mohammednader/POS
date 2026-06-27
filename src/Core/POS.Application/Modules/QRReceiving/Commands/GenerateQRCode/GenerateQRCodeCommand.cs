using MediatR;

namespace POS.Application.Modules.QRReceiving.Commands.GenerateQRCode;

public record GenerateQRCodeCommand(string SenderSignature, Guid? LinkedGrnId = null, int ExpiryMinutes = 60)
    : IRequest<GenerateQRCodeResult>;

public record GenerateQRCodeResult(Guid SessionId, string QrCode, DateTime ExpiresAt);
