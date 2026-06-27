using MediatR;
using POS.Domain.Entities.Audit;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Audit.Queries.GetAuditLogs;

public class GetAuditLogsByEntityQueryHandler(IGenericRepository<AuditLog> repo)
    : IRequestHandler<GetAuditLogsByEntityQuery, IReadOnlyList<AuditLogDto>>
{
    public async Task<IReadOnlyList<AuditLogDto>> Handle(GetAuditLogsByEntityQuery request, CancellationToken ct)
    {
        var list = await repo.FindAsync(a =>
            a.EntityName == request.EntityName &&
            (request.EntityId == null || a.EntityId == request.EntityId), ct);

        return list.OrderByDescending(a => a.Timestamp).Select(Map).ToList();
    }

    public static AuditLogDto Map(AuditLog a) =>
        new(a.Id, a.EntityName, a.EntityId, a.Action.ToString(),
            a.OldValues, a.NewValues, a.ChangedColumns,
            a.UserId, a.UserName, a.IpAddress, a.Timestamp);
}

public class GetAuditLogsByDateRangeQueryHandler(IGenericRepository<AuditLog> repo)
    : IRequestHandler<GetAuditLogsByDateRangeQuery, IReadOnlyList<AuditLogDto>>
{
    public async Task<IReadOnlyList<AuditLogDto>> Handle(GetAuditLogsByDateRangeQuery request, CancellationToken ct)
    {
        var list = await repo.FindAsync(a =>
            a.Timestamp >= request.FromDate && a.Timestamp <= request.ToDate &&
            (request.UserId == null || a.UserId == request.UserId), ct);

        return list.OrderByDescending(a => a.Timestamp)
            .Select(GetAuditLogsByEntityQueryHandler.Map).ToList();
    }
}

public class GetUserActionLogsQueryHandler(IGenericRepository<UserActionLog> repo)
    : IRequestHandler<GetUserActionLogsQuery, IReadOnlyList<UserActionLogDto>>
{
    public async Task<IReadOnlyList<UserActionLogDto>> Handle(GetUserActionLogsQuery request, CancellationToken ct)
    {
        var list = await repo.FindAsync(a =>
            a.PerformedAt >= request.FromDate && a.PerformedAt <= request.ToDate &&
            (request.ActionType == null || a.ActionType == request.ActionType) &&
            (request.UserId == null || a.UserId == request.UserId), ct);

        return list.OrderByDescending(a => a.PerformedAt).Select(a => new UserActionLogDto(
            a.Id, a.ActionType.ToString(), a.Description,
            a.UserId, a.UserName, a.ReferenceType, a.ReferenceId,
            a.Metadata, a.IpAddress, a.IsSuccessful, a.PerformedAt)).ToList();
    }
}
