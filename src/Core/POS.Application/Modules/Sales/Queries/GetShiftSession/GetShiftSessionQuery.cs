using MediatR;

namespace POS.Application.Modules.Sales.Queries.GetShiftSession;

public record GetShiftSessionQuery(Guid ShiftId) : IRequest<ShiftSessionDto?>;
public record ShiftSessionDto(
    Guid Id,
    string CashierId,
    Guid WarehouseId,
    decimal OpeningFloat,
    decimal? ClosingCash,
    decimal? ExpectedCash,
    decimal? Variance,
    bool IsClosed,
    DateTime OpenedAt,
    DateTime? ClosedAt);
