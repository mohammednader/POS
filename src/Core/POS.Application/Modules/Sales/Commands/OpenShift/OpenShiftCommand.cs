using MediatR;
namespace POS.Application.Modules.Sales.Commands.OpenShift;
public record OpenShiftCommand(
    string CashierId,
    Guid WarehouseId,
    decimal OpeningFloat
) : IRequest<Guid>;
