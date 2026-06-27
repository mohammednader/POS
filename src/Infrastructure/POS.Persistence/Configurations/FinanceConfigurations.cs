using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Entities.Finance;

namespace POS.Persistence.Configurations;

public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
{
    public void Configure(EntityTypeBuilder<Invoice> b)
    {
        b.ToTable("Invoices");
        b.HasKey(x => x.Id);
        b.Property(x => x.InvoiceNumber).IsRequired().HasMaxLength(50);
        b.Property(x => x.InvoiceType).HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.SubTotal).HasPrecision(18, 4);
        b.Property(x => x.TaxAmount).HasPrecision(18, 4);
        b.Property(x => x.TotalAmount).HasPrecision(18, 4);
        b.Property(x => x.Currency).IsRequired().HasMaxLength(3);
        b.Property(x => x.QrCode).HasMaxLength(2000);
        b.Property(x => x.EInvoiceUuid).HasMaxLength(100);
        b.Property(x => x.CreatedBy).HasMaxLength(100);
        b.Property(x => x.UpdatedBy).HasMaxLength(100);
        b.HasIndex(x => x.InvoiceNumber).IsUnique();
        b.HasIndex(x => x.OrderId);
        b.HasIndex(x => x.CustomerId);
        b.HasIndex(x => x.IssueDate);
        b.HasIndex(x => x.InvoiceType);
        b.HasIndex(x => x.Status);

        b.HasMany(x => x.Lines)
            .WithOne()
            .HasForeignKey(l => l.InvoiceId)
            .OnDelete(DeleteBehavior.Cascade);
        b.Metadata.FindNavigation(nameof(Invoice.Lines))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);
    }
}

public class InvoiceLineConfiguration : IEntityTypeConfiguration<InvoiceLine>
{
    public void Configure(EntityTypeBuilder<InvoiceLine> b)
    {
        b.ToTable("InvoiceLines");
        b.HasKey(x => x.Id);
        b.Property(x => x.Description).IsRequired().HasMaxLength(500);
        b.Property(x => x.Quantity).HasPrecision(18, 3);
        b.Property(x => x.UnitPrice).HasPrecision(18, 4);
        b.Property(x => x.TaxRate).HasPrecision(5, 4);
        b.Ignore(x => x.LineTotal);
        b.Ignore(x => x.TaxAmount);
    }
}

public class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
{
    public void Configure(EntityTypeBuilder<Expense> b)
    {
        b.ToTable("Expenses");
        b.HasKey(x => x.Id);
        b.Property(x => x.Category).IsRequired().HasMaxLength(100);
        b.Property(x => x.CostCenter).HasMaxLength(100);
        b.Property(x => x.Amount).HasPrecision(18, 4);
        b.Property(x => x.PaymentMethod).HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.AttachmentUrl).HasMaxLength(500);
        b.Property(x => x.Notes).HasMaxLength(1000);
        b.Property(x => x.CreatedBy).HasMaxLength(100);
        b.Property(x => x.UpdatedBy).HasMaxLength(100);
        b.HasIndex(x => x.ExpenseDate);
        b.HasIndex(x => x.Category);
        b.HasIndex(x => x.CostCenter);
    }
}

public class PaymentOrderConfiguration : IEntityTypeConfiguration<PaymentOrder>
{
    public void Configure(EntityTypeBuilder<PaymentOrder> b)
    {
        b.ToTable("PaymentOrders");
        b.HasKey(x => x.Id);
        b.Property(x => x.PoNumber).IsRequired().HasMaxLength(50);
        b.Property(x => x.Beneficiary).IsRequired().HasMaxLength(200);
        b.Property(x => x.Amount).HasPrecision(18, 4);
        b.Property(x => x.Currency).IsRequired().HasMaxLength(3);
        b.Property(x => x.PaymentMethod).HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.LinkedReference).HasMaxLength(100);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.ApprovedBy).HasMaxLength(100);
        b.Property(x => x.AttachmentUrl).HasMaxLength(500);
        b.Property(x => x.CreatedBy).HasMaxLength(100);
        b.Property(x => x.UpdatedBy).HasMaxLength(100);
        b.HasIndex(x => x.PoNumber).IsUnique();
        b.HasIndex(x => x.Status);
    }
}

public class ReceiptOrderConfiguration : IEntityTypeConfiguration<ReceiptOrder>
{
    public void Configure(EntityTypeBuilder<ReceiptOrder> b)
    {
        b.ToTable("ReceiptOrders");
        b.HasKey(x => x.Id);
        b.Property(x => x.RoNumber).IsRequired().HasMaxLength(50);
        b.Property(x => x.Payer).IsRequired().HasMaxLength(200);
        b.Property(x => x.Amount).HasPrecision(18, 4);
        b.Property(x => x.Currency).IsRequired().HasMaxLength(3);
        b.Property(x => x.PaymentMethod).HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.LinkedReference).HasMaxLength(100);
        b.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.VerifiedBy).HasMaxLength(100);
        b.Property(x => x.CreatedBy).HasMaxLength(100);
        b.Property(x => x.UpdatedBy).HasMaxLength(100);
        b.HasIndex(x => x.RoNumber).IsUnique();
        b.HasIndex(x => x.Status);
    }
}

public class QRReceivingSessionConfiguration : IEntityTypeConfiguration<QRReceivingSession>
{
    public void Configure(EntityTypeBuilder<QRReceivingSession> b)
    {
        b.ToTable("QRReceivingSessions");
        b.HasKey(x => x.Id);
        b.Property(x => x.QrCode).IsRequired().HasMaxLength(200);
        b.Property(x => x.SenderSignature).IsRequired().HasMaxLength(200);
        b.Property(x => x.ReceivedBy).HasMaxLength(100);
        b.Property(x => x.DiscrepancyNotes).HasMaxLength(1000);
        b.Property(x => x.CreatedBy).HasMaxLength(100);
        b.Property(x => x.UpdatedBy).HasMaxLength(100);
        b.HasIndex(x => x.QrCode).IsUnique();
        b.HasIndex(x => x.IsUsed);
        b.HasIndex(x => x.ExpiresAt);
    }
}
