using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Entities.Audit;

namespace POS.Persistence.Configurations;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> b)
    {
        b.ToTable("AuditLogs");
        b.HasKey(x => x.Id);
        b.Property(x => x.EntityName).IsRequired().HasMaxLength(100);
        b.Property(x => x.EntityId).IsRequired().HasMaxLength(50);
        b.Property(x => x.Action).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.OldValues).HasColumnType("nvarchar(max)");
        b.Property(x => x.NewValues).HasColumnType("nvarchar(max)");
        b.Property(x => x.ChangedColumns).HasMaxLength(2000);
        b.Property(x => x.UserId).HasMaxLength(100);
        b.Property(x => x.UserName).HasMaxLength(100);
        b.Property(x => x.IpAddress).HasMaxLength(45);
        b.HasIndex(x => x.EntityName);
        b.HasIndex(x => x.EntityId);
        b.HasIndex(x => x.Timestamp);
        b.HasIndex(x => x.UserId);
    }
}

public class UserActionLogConfiguration : IEntityTypeConfiguration<UserActionLog>
{
    public void Configure(EntityTypeBuilder<UserActionLog> b)
    {
        b.ToTable("UserActionLogs");
        b.HasKey(x => x.Id);
        b.Property(x => x.ActionType).HasConversion<string>().HasMaxLength(40);
        b.Property(x => x.Description).IsRequired().HasMaxLength(500);
        b.Property(x => x.UserId).HasMaxLength(100);
        b.Property(x => x.UserName).HasMaxLength(100);
        b.Property(x => x.ReferenceType).HasMaxLength(60);
        b.Property(x => x.Metadata).HasColumnType("nvarchar(max)");
        b.Property(x => x.IpAddress).HasMaxLength(45);
        b.Property(x => x.UserAgent).HasMaxLength(500);
        b.HasIndex(x => x.ActionType);
        b.HasIndex(x => x.UserId);
        b.HasIndex(x => x.PerformedAt);
    }
}
