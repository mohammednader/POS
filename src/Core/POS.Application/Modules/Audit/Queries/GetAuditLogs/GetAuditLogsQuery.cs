using MediatR;
using POS.Domain.Enums;

namespace POS.Application.Modules.Audit.Queries.GetAuditLogs;

public record GetAuditLogsByEntityQuery(string EntityName, string? EntityId = null) : IRequest<IReadOnlyList<AuditLogDto>>;
public record GetAuditLogsByDateRangeQuery(DateTime FromDate, DateTime ToDate, string? UserId = null) : IRequest<IReadOnlyList<AuditLogDto>>;
public record GetUserActionLogsQuery(DateTime FromDate, DateTime ToDate, UserActionType? ActionType = null, string? UserId = null) : IRequest<IReadOnlyList<UserActionLogDto>>;

public record AuditLogDto(
    Guid Id, string EntityName, string EntityId, string Action,
    string? OldValues, string? NewValues, string? ChangedColumns,
    string? UserId, string? UserName, string? IpAddress, DateTime Timestamp);

public record UserActionLogDto(
    Guid Id, string ActionType, string Description,
    string? UserId, string? UserName,
    string? ReferenceType, Guid? ReferenceId,
    string? Metadata, string? IpAddress,
    bool IsSuccessful, DateTime PerformedAt);
