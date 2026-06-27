using Microsoft.EntityFrameworkCore;
using POS.Domain.Entities.Audit;
using POS.Domain.Entities.Customers;
using POS.Domain.Entities.Finance;
using POS.Domain.Entities.Identity;
using POS.Domain.Entities.Inventory;
using POS.Domain.Entities.Purchases;
using POS.Domain.Entities.Sales;
namespace POS.Persistence;
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductRecipeLine> ProductRecipeLines => Set<ProductRecipeLine>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<StockBalance> StockBalances => Set<StockBalance>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<GoodsReceiptNote> GoodsReceiptNotes => Set<GoodsReceiptNote>();
    public DbSet<GoodsReceiptNoteLine> GoodsReceiptNoteLines => Set<GoodsReceiptNoteLine>();
    public DbSet<GoodsIssueNote> GoodsIssueNotes => Set<GoodsIssueNote>();
    public DbSet<GoodsIssueNoteLine> GoodsIssueNoteLines => Set<GoodsIssueNoteLine>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<PurchaseOrderLine> PurchaseOrderLines => Set<PurchaseOrderLine>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderLine> OrderLines => Set<OrderLine>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<ShiftSession> ShiftSessions => Set<ShiftSession>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceLine> InvoiceLines => Set<InvoiceLine>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<PaymentOrder> PaymentOrders => Set<PaymentOrder>();
    public DbSet<ReceiptOrder> ReceiptOrders => Set<ReceiptOrder>();
    public DbSet<QRReceivingSession> QRReceivingSessions => Set<QRReceivingSession>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<UserActionLog> UserActionLogs => Set<UserActionLog>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
