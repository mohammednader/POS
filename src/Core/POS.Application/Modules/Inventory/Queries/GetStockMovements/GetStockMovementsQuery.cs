using MediatR;
using POS.Domain.Enums;

namespace POS.Application.Modules.Inventory.Queries.GetStockMovements;

public record GetStockMovementsQuery(
    Guid? ProductId = null,
    Guid? WarehouseId = null,
    DateTime? FromDate = null,
    DateTime? ToDate = null,
    StockMovementType? MovementType = null) : IRequest<IReadOnlyList<StockMovementDto>>;

public record StockMovementDto(
    Guid Id,
    Guid ProductId,
    Guid WarehouseId,
    string MovementType,
    decimal Quantity,
    decimal UnitCost,
    string? ReferenceDocumentType,
    Guid? ReferenceDocumentId,
    string? ReasonCode,
    DateTime MovedAt,
    string MovedBy);
