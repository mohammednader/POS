using MediatR;
using Microsoft.AspNetCore.Mvc;
using POS.Application.Modules.QRReceiving.Commands.GenerateQRCode;
using POS.Application.Modules.QRReceiving.Commands.ScanAndConfirmQR;
using POS.Application.Modules.QRReceiving.Queries.GetActiveQRSessions;

namespace POS.WebAPI.Controllers;

[ApiController]
[Route("api/qr")]
public class QRReceivingController(IMediator mediator) : ControllerBase
{
    [HttpPost("generate")]
    public async Task<IActionResult> Generate([FromBody] GenerateQRCodeCommand cmd, CancellationToken ct)
        => Ok(await mediator.Send(cmd, ct));

    [HttpPost("scan")]
    public async Task<IActionResult> Scan([FromBody] ScanAndConfirmQRCommand cmd, CancellationToken ct)
        => Ok(new { sessionId = await mediator.Send(cmd, ct) });

    [HttpGet("active")]
    public async Task<IActionResult> GetActive(CancellationToken ct)
        => Ok(await mediator.Send(new GetActiveQRSessionsQuery(), ct));
}
