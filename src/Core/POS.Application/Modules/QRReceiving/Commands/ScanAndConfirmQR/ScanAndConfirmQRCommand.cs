using MediatR;

namespace POS.Application.Modules.QRReceiving.Commands.ScanAndConfirmQR;

public record ScanAndConfirmQRCommand(
    string QrCode,
    string ReceivedBy,
    bool HasDiscrepancy = false,
    string? DiscrepancyNotes = null) : IRequest<Guid>;
