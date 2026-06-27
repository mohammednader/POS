using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Entities.Sales;

namespace POS.Persistence.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> b)
    {
        b.ToTable("Orders");
        b.HasKey(x => x.Id);
        b.Property(x => x.OrderNumber).IsRequired().HasMaxLength(50);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.SalesChannel).IsRequired().HasMaxLength(50);
        b.Property(x => x.TableReference).HasMaxLength(50);
        b.Property(x => x.VoidReason).HasMaxLength(500);
        b.Property(x => x.SubTotal).HasPrecision(18, 4);
        b.Property(x => x.DiscountAmount).HasPrecision(18, 4);
        b.Property(x => x.TaxAmount).HasPrecision(18, 4);
        b.Property(x => x.TotalAmount).HasPrecision(18, 4);
        b.Property(x => x.CreatedBy).HasMaxLength(100);
        b.Property(x => x.UpdatedBy).HasMaxLength(100);
        b.HasIndex(x => x.OrderNumber).IsUnique();
        b.HasIndex(x => x.ShiftSessionId);
        b.HasIndex(x => x.WarehouseId);
        b.HasIndex(x => x.Status);
        b.HasIndex(x => x.CreatedAt);

        b.HasMany(x => x.Lines)
            .WithOne()
            .HasForeignKey(l => l.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
        b.Metadata.FindNavigation(nameof(Order.Lines))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);

        b.HasMany(x => x.Payments)
            .WithOne()
            .HasForeignKey(p => p.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
        b.Metadata.FindNavigation(nameof(Order.Payments))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);
    }
}

public class OrderLineConfiguration : IEntityTypeConfiguration<OrderLine>
{
    public void Configure(EntityTypeBuilder<OrderLine> b)
    {
        b.ToTable("OrderLines");
        b.HasKey(x => x.Id);
        b.Property(x => x.ProductName).IsRequired().HasMaxLength(200);
        b.Property(x => x.Quantity).HasPrecision(18, 3);
        b.Property(x => x.UnitPrice).HasPrecision(18, 4);
        b.Property(x => x.TaxRate).HasPrecision(5, 4);
        b.Property(x => x.DiscountAmount).HasPrecision(18, 4);
        b.Ignore(x => x.LineTotal);
        b.Ignore(x => x.TaxAmount);
    }
}

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> b)
    {
        b.ToTable("Payments");
        b.HasKey(x => x.Id);
        b.Property(x => x.Method).HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.Amount).HasPrecision(18, 4);
        b.Property(x => x.Reference).HasMaxLength(200);
    }
}

public class ShiftSessionConfiguration : IEntityTypeConfiguration<ShiftSession>
{
    public void Configure(EntityTypeBuilder<ShiftSession> b)
    {
        b.ToTable("ShiftSessions");
        b.HasKey(x => x.Id);
        b.Property(x => x.CashierId).IsRequired().HasMaxLength(100);
        b.Property(x => x.OpeningFloat).HasPrecision(18, 4);
        b.Property(x => x.ClosingCash).HasPrecision(18, 4);
        b.Property(x => x.ExpectedCash).HasPrecision(18, 4);
        b.Property(x => x.Variance).HasPrecision(18, 4);
        b.Property(x => x.CreatedBy).HasMaxLength(100);
        b.Property(x => x.UpdatedBy).HasMaxLength(100);
        b.HasIndex(x => x.CashierId);
        b.HasIndex(x => x.WarehouseId);
        b.HasIndex(x => x.OpenedAt);
        b.HasIndex(x => x.IsClosed);
    }
}
