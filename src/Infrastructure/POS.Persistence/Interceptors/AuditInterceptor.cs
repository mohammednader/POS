using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using POS.Domain.Common;
using POS.Domain.Entities.Audit;
using POS.Domain.Enums;
using POS.Domain.Interfaces.Services;
using System.Text.Json;

namespace POS.Persistence.Interceptors;

public class AuditInterceptor(ICurrentUserService? currentUser = null) : SaveChangesInterceptor
{
    private static readonly HashSet<string> ExcludedEntityNames = new()
    {
        nameof(AuditLog), nameof(UserActionLog)
    };

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        if (eventData.Context is not null)
            CaptureAudits(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        if (eventData.Context is not null)
            CaptureAudits(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    private void CaptureAudits(DbContext context)
    {
        var entries = context.ChangeTracker.Entries<BaseEntity>()
            .Where(e => !ExcludedEntityNames.Contains(e.Entity.GetType().Name) &&
                        e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .ToList();

        if (entries.Count == 0) return;

        var userId = currentUser?.UserId;
        var userName = currentUser?.UserName;
        var ip = currentUser?.IpAddress;

        var audits = new List<AuditLog>();

        foreach (var entry in entries)
        {
            var entityName = entry.Entity.GetType().Name;
            var entityId = entry.Entity.Id.ToString();
            var action = entry.State switch
            {
                EntityState.Added => AuditAction.Created,
                EntityState.Deleted => AuditAction.Deleted,
                _ => AuditAction.Updated
            };

            string? oldValues = null;
            string? newValues = null;
            string? changedColumns = null;

            switch (entry.State)
            {
                case EntityState.Added:
                    newValues = SerializeValues(entry.CurrentValues);
                    break;
                case EntityState.Deleted:
                    oldValues = SerializeValues(entry.OriginalValues);
                    break;
                case EntityState.Modified:
                    var (oldDict, newDict, changed) = ExtractChanges(entry);
                    if (changed.Count == 0) continue;
                    oldValues = JsonSerializer.Serialize(oldDict);
                    newValues = JsonSerializer.Serialize(newDict);
                    changedColumns = string.Join(",", changed);
                    break;
            }

            audits.Add(AuditLog.Create(entityName, entityId, action, oldValues, newValues,
                changedColumns, userId, userName, ip));
        }

        if (audits.Count > 0)
            context.Set<AuditLog>().AddRange(audits);
    }

    private static string SerializeValues(PropertyValues values)
    {
        var dict = new Dictionary<string, object?>();
        foreach (var prop in values.Properties)
        {
            if (prop.IsShadowProperty()) continue;
            dict[prop.Name] = values[prop];
        }
        return JsonSerializer.Serialize(dict);
    }

    private static (Dictionary<string, object?> Old, Dictionary<string, object?> New, List<string> Changed) ExtractChanges(EntityEntry entry)
    {
        var oldDict = new Dictionary<string, object?>();
        var newDict = new Dictionary<string, object?>();
        var changed = new List<string>();

        foreach (var prop in entry.Properties)
        {
            if (prop.Metadata.IsShadowProperty()) continue;
            if (prop.IsModified && !Equals(prop.OriginalValue, prop.CurrentValue))
            {
                oldDict[prop.Metadata.Name] = prop.OriginalValue;
                newDict[prop.Metadata.Name] = prop.CurrentValue;
                changed.Add(prop.Metadata.Name);
            }
        }

        return (oldDict, newDict, changed);
    }
}
