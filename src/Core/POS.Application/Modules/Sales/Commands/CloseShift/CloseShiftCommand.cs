using MediatR;
namespace POS.Application.Modules.Sales.Commands.CloseShift;
public record CloseShiftCommand(Guid ShiftId, decimal ClosingCash) : IRequest<Unit>;
