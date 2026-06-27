using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using POS.Domain.Entities.Inventory;

namespace POS.Persistence.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> b)
    {
        b.ToTable("Categories");
        b.HasKey(x => x.Id);
        b.Property(x => x.Name).IsRequired().HasMaxLength(100);
        b.Property(x => x.NameAr).IsRequired().HasMaxLength(100);
        b.HasIndex(x => new { x.Name, x.ParentCategoryId }).IsUnique();
        b.Property(x => x.CreatedBy).HasMaxLength(100);
        b.Property(x => x.UpdatedBy).HasMaxLength(100);
    }
}

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> b)
    {
        b.ToTable("Products");
        b.HasKey(x => x.Id);
        b.Property(x => x.Sku).IsRequired().HasMaxLength(50);
        b.Property(x => x.Barcode).IsRequired().HasMaxLength(50);
        b.Property(x => x.Name).IsRequired().HasMaxLength(200);
        b.Property(x => x.NameAr).IsRequired().HasMaxLength(200);
        b.Property(x => x.Description).HasMaxLength(1000);
        b.Property(x => x.UnitOfMeasure).IsRequired().HasMaxLength(20);
        b.Property(x => x.CostPrice).HasPrecision(18, 4);
        b.Property(x => x.SellingPrice).HasPrecision(18, 4);
        b.Property(x => x.TaxRate).HasPrecision(5, 4);
        b.Property(x => x.ReorderPoint).HasPrecision(18, 3);
        b.Property(x => x.MinStock).HasPrecision(18, 3);
        b.Property(x => x.MaxStock).HasPrecision(18, 3);
        b.Property(x => x.ImageUrl).HasMaxLength(500);
        b.Property(x => x.CreatedBy).HasMaxLength(100);
        b.Property(x => x.UpdatedBy).HasMaxLength(100);
        b.HasIndex(x => x.Sku).IsUnique();
        b.HasIndex(x => x.Barcode).IsUnique();
        b.HasIndex(x => x.CategoryId);
        b.HasIndex(x => x.IsActive);

        b.HasMany(x => x.RecipeLines)
            .WithOne()
            .HasForeignKey(l => l.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
        b.Metadata.FindNavigation(nameof(Product.RecipeLines))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);
    }
}

public class ProductRecipeLineConfiguration : IEntityTypeConfiguration<ProductRecipeLine>
{
    public void Configure(EntityTypeBuilder<ProductRecipeLine> b)
    {
        b.ToTable("ProductRecipeLines");
        b.HasKey(x => x.Id);
        b.Property(x => x.Quantity).HasPrecision(18, 3);
        b.Property(x => x.UnitOfMeasure).IsRequired().HasMaxLength(20);
        b.HasIndex(x => new { x.ProductId, x.IngredientProductId }).IsUnique();
    }
}

public class WarehouseConfiguration : IEntityTypeConfiguration<Warehouse>
{
    public void Configure(EntityTypeBuilder<Warehouse> b)
    {
        b.ToTable("Warehouses");
        b.HasKey(x => x.Id);
        b.Property(x => x.Code).IsRequired().HasMaxLength(20);
        b.Property(x => x.Name).IsRequired().HasMaxLength(200);
        b.Property(x => x.Type).HasConversion<string>().HasMaxLength(30);
        b.HasIndex(x => x.Code).IsUnique();
        b.Property(x => x.CreatedBy).HasMaxLength(100);
        b.Property(x => x.UpdatedBy).HasMaxLength(100);
    }
}

public class StockBalanceConfiguration : IEntityTypeConfiguration<StockBalance>
{
    public void Configure(EntityTypeBuilder<StockBalance> b)
    {
        b.ToTable("StockBalances");
        b.HasKey(x => x.Id);
        b.Property(x => x.QuantityOnHand).HasPrecision(18, 3);
        b.Property(x => x.QuantityReserved).HasPrecision(18, 3);
        b.Property(x => x.WeightedAverageCost).HasPrecision(18, 4);
        b.Ignore(x => x.QuantityAvailable);
        b.HasIndex(x => new { x.ProductId, x.WarehouseId }).IsUnique();
    }
}

public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> b)
    {
        b.ToTable("StockMovements");
        b.HasKey(x => x.Id);
        b.Property(x => x.MovementType).HasConversion<string>().HasMaxLength(40);
        b.Property(x => x.Quantity).HasPrecision(18, 3);
        b.Property(x => x.UnitCost).HasPrecision(18, 4);
        b.Property(x => x.ReferenceDocumentType).HasMaxLength(30);
        b.Property(x => x.ReasonCode).HasMaxLength(100);
        b.Property(x => x.Notes).HasMaxLength(500);
        b.Property(x => x.MovedBy).IsRequired().HasMaxLength(100);
        b.HasIndex(x => x.ProductId);
        b.HasIndex(x => x.WarehouseId);
        b.HasIndex(x => x.MovedAt);
        b.HasIndex(x => x.MovementType);
    }
}

public class GoodsReceiptNoteConfiguration : IEntityTypeConfiguration<GoodsReceiptNote>
{
    public void Configure(EntityTypeBuilder<GoodsReceiptNote> b)
    {
        b.ToTable("GoodsReceiptNotes");
        b.HasKey(x => x.Id);
        b.Property(x => x.GrnNumber).IsRequired().HasMaxLength(50);
        b.Property(x => x.SourceType).HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.ReceivedBy).IsRequired().HasMaxLength(100);
        b.HasIndex(x => x.GrnNumber).IsUnique();
        b.HasIndex(x => x.LinkedPurchaseOrderId);
        b.HasIndex(x => x.WarehouseId);
        b.Property(x => x.CreatedBy).HasMaxLength(100);
        b.Property(x => x.UpdatedBy).HasMaxLength(100);

        b.HasMany(x => x.Lines)
            .WithOne()
            .HasForeignKey(l => l.GrnId)
            .OnDelete(DeleteBehavior.Cascade);
        b.Metadata.FindNavigation(nameof(GoodsReceiptNote.Lines))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);
    }
}

public class GoodsReceiptNoteLineConfiguration : IEntityTypeConfiguration<GoodsReceiptNoteLine>
{
    public void Configure(EntityTypeBuilder<GoodsReceiptNoteLine> b)
    {
        b.ToTable("GoodsReceiptNoteLines");
        b.HasKey(x => x.Id);
        b.Property(x => x.OrderedQuantity).HasPrecision(18, 3);
        b.Property(x => x.ReceivedQuantity).HasPrecision(18, 3);
        b.Property(x => x.UnitCost).HasPrecision(18, 4);
        b.Property(x => x.Notes).HasMaxLength(500);
    }
}

public class GoodsIssueNoteConfiguration : IEntityTypeConfiguration<GoodsIssueNote>
{
    public void Configure(EntityTypeBuilder<GoodsIssueNote> b)
    {
        b.ToTable("GoodsIssueNotes");
        b.HasKey(x => x.Id);
        b.Property(x => x.GinNumber).IsRequired().HasMaxLength(50);
        b.Property(x => x.SourceType).HasConversion<string>().HasMaxLength(30);
        b.Property(x => x.ReasonCode).IsRequired().HasMaxLength(100);
        b.HasIndex(x => x.GinNumber).IsUnique();
        b.HasIndex(x => x.WarehouseId);
        b.Property(x => x.CreatedBy).HasMaxLength(100);
        b.Property(x => x.UpdatedBy).HasMaxLength(100);

        b.HasMany(x => x.Lines)
            .WithOne()
            .HasForeignKey(l => l.GinId)
            .OnDelete(DeleteBehavior.Cascade);
        b.Metadata.FindNavigation(nameof(GoodsIssueNote.Lines))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);
    }
}

public class GoodsIssueNoteLineConfiguration : IEntityTypeConfiguration<GoodsIssueNoteLine>
{
    public void Configure(EntityTypeBuilder<GoodsIssueNoteLine> b)
    {
        b.ToTable("GoodsIssueNoteLines");
        b.HasKey(x => x.Id);
        b.Property(x => x.Quantity).HasPrecision(18, 3);
        b.Property(x => x.UnitCost).HasPrecision(18, 4);
    }
}
