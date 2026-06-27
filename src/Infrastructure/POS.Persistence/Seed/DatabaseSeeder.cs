using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using POS.Domain.Common;
using POS.Domain.Entities.Customers;
using POS.Domain.Entities.Finance;
using POS.Domain.Entities.Identity;
using POS.Domain.Entities.Inventory;
using POS.Domain.Entities.Purchases;
using POS.Domain.Entities.Sales;
using POS.Domain.Enums;
using POS.Domain.Interfaces.Services;

namespace POS.Persistence.Seed;

public class DatabaseSeeder(
    ApplicationDbContext context,
    IPasswordHasher passwordHasher,
    IConfiguration configuration,
    ILogger<DatabaseSeeder> logger)
{
    private bool _demoDataEnabled;
    private string _adminPassword = "Admin@123";
    private string _userPassword = "Welcome@123";

    public async Task SeedAsync(CancellationToken ct = default)
    {
        var resetDatabase = configuration.GetValue("Seed:ResetDatabase", true);
        if (resetDatabase)
        {
            logger.LogWarning("Seed:ResetDatabase=true — dropping and recreating database.");
            await context.Database.EnsureDeletedAsync(ct);
        }

        await context.Database.MigrateAsync(ct);

        _demoDataEnabled = configuration.GetValue("Seed:EnableDemoData", true);
        _adminPassword   = configuration.GetValue("Seed:DefaultAdminPassword", _adminPassword)!;
        _userPassword    = configuration.GetValue("Seed:DefaultUserPassword",  _userPassword)!;

        await SeedRolesAsync(ct);
        await context.SaveChangesAsync(ct);

        await SeedWarehousesAsync(ct);
        await SeedCategoriesAsync(ct);
        await SeedSuppliersAsync(ct);
        await SeedCustomersAsync(ct);
        await context.SaveChangesAsync(ct);

        await SeedProductsAsync(ct);
        await context.SaveChangesAsync(ct);

        await SeedUsersAsync(ct);
        await context.SaveChangesAsync(ct);

        if (_demoDataEnabled)
        {
            await SeedStockBalancesAsync(ct);
            await SeedPurchaseOrdersAsync(ct);
            await SeedGoodsReceiptNotesAsync(ct);
            await SeedShiftAndSalesAsync(ct);
            await SeedGoodsIssueNotesAsync(ct);
            await SeedInvoicesAsync(ct);
            await SeedExpensesAsync(ct);
            await SeedPaymentAndReceiptOrdersAsync(ct);
            await SeedQRReceivingAsync(ct);
            await context.SaveChangesAsync(ct);
        }

        logger.LogInformation("Database seeding completed.");
    }

    // ---------- IDENTITY ----------

    private async Task SeedRolesAsync(CancellationToken ct)
    {
        if (await context.Roles.AnyAsync(ct)) return;
        logger.LogInformation("Seeding roles & permissions...");

        var admin = Role.Create(Roles.Administrator, "Full system access", isSystem: true);
        foreach (var p in Permissions.All) admin.GrantPermission(p);

        var manager = Role.Create(Roles.Manager, "Branch / operations manager");
        foreach (var p in new[]
        {
            Permissions.Sales_View, Permissions.Sales_Create, Permissions.Sales_Void, Permissions.Sales_Refund,
            Permissions.Products_View, Permissions.Products_Manage,
            Permissions.Inventory_View, Permissions.Inventory_Adjust, Permissions.Inventory_Transfer,
            Permissions.Purchases_View, Permissions.Purchases_Manage, Permissions.Purchases_Approve,
            Permissions.Customers_View, Permissions.Customers_Manage,
            Permissions.Suppliers_View, Permissions.Suppliers_Manage,
            Permissions.Warehouses_View, Permissions.Warehouses_Manage,
            Permissions.Invoices_View, Permissions.Invoices_Manage,
            Permissions.Expenses_View, Permissions.Expenses_Manage,
            Permissions.Finance_Payments, Permissions.Finance_Receipts, Permissions.Finance_Approve,
            Permissions.Reports_View, Permissions.Reports_Export,
            Permissions.Audit_View,
            Permissions.Shifts_Open, Permissions.Shifts_Close
        }) manager.GrantPermission(p);

        var cashier = Role.Create(Roles.Cashier, "Front-of-house cashier");
        foreach (var p in new[]
        {
            Permissions.Sales_View, Permissions.Sales_Create,
            Permissions.Products_View,
            Permissions.Customers_View, Permissions.Customers_Manage,
            Permissions.Invoices_View, Permissions.Invoices_Manage,
            Permissions.Shifts_Open, Permissions.Shifts_Close
        }) cashier.GrantPermission(p);

        var stockKeeper = Role.Create(Roles.StockKeeper, "Inventory & warehouse staff");
        foreach (var p in new[]
        {
            Permissions.Products_View,
            Permissions.Inventory_View, Permissions.Inventory_Adjust, Permissions.Inventory_Transfer,
            Permissions.Purchases_View, Permissions.Purchases_Manage,
            Permissions.Suppliers_View,
            Permissions.Warehouses_View
        }) stockKeeper.GrantPermission(p);

        var accountant = Role.Create(Roles.Accountant, "Finance and reporting");
        foreach (var p in new[]
        {
            Permissions.Invoices_View, Permissions.Invoices_Manage,
            Permissions.Expenses_View, Permissions.Expenses_Manage,
            Permissions.Finance_Payments, Permissions.Finance_Receipts, Permissions.Finance_Approve,
            Permissions.Reports_View, Permissions.Reports_Export,
            Permissions.Audit_View,
            Permissions.Customers_View, Permissions.Suppliers_View
        }) accountant.GrantPermission(p);

        context.Roles.AddRange(admin, manager, cashier, stockKeeper, accountant);
    }

    private async Task SeedUsersAsync(CancellationToken ct)
    {
        if (await context.Users.AnyAsync(ct)) return;
        logger.LogInformation("Seeding users...");

        var roles = await context.Roles.ToDictionaryAsync(r => r.Name, ct);
        var riyadh = await context.Warehouses.FirstOrDefaultAsync(w => w.Code == "WH-BR-01", ct);
        var jeddah = await context.Warehouses.FirstOrDefaultAsync(w => w.Code == "WH-BR-02", ct);

        var (adminHash, adminSalt) = passwordHasher.Hash(_adminPassword);
        var (userHash, userSalt)   = passwordHasher.Hash(_userPassword);

        User Build(string username, string email, string fullName, string roleName,
            Guid? warehouseId = null, bool useAdminPw = false)
        {
            var hash = useAdminPw ? adminHash : userHash;
            var salt = useAdminPw ? adminSalt : userSalt;
            var u = User.Create(username, email, fullName, hash, salt, warehouseId);
            if (roles.TryGetValue(roleName, out var role)) u.AssignRole(role.Id);
            return u;
        }

        var admin    = Build("admin",     "admin@pos.local",      "System Administrator", Roles.Administrator, useAdminPw: true);
        var manager  = Build("manager",   "manager@pos.local",    "Sara Al-Otaibi",       Roles.Manager,    riyadh?.Id);
        var cashier1 = Build("cashier1",  "cashier1@pos.local",   "Khalid Al-Harbi",      Roles.Cashier,    riyadh?.Id);
        var cashier2 = Build("cashier2",  "cashier2@pos.local",   "Noura Al-Mansouri",    Roles.Cashier,    jeddah?.Id);
        var stock    = Build("stock",     "stock@pos.local",      "Omar Al-Sayed",        Roles.StockKeeper);
        var accountant = Build("accountant", "accountant@pos.local", "Hala Al-Qasim",     Roles.Accountant);

        context.Users.AddRange(admin, manager, cashier1, cashier2, stock, accountant);
    }

    // ---------- MASTER DATA ----------

    private async Task SeedWarehousesAsync(CancellationToken ct)
    {
        if (await context.Warehouses.AnyAsync(ct)) return;
        logger.LogInformation("Seeding warehouses...");
        context.Warehouses.AddRange(
            Warehouse.Create("WH-CENTRAL", "Central Warehouse",       WarehouseType.CentralDistribution),
            Warehouse.Create("WH-BR-01",   "Riyadh Main Branch",      WarehouseType.BranchStore),
            Warehouse.Create("WH-BR-02",   "Jeddah Branch",           WarehouseType.BranchStore),
            Warehouse.Create("WH-KITCHEN", "Kitchen Production Area", WarehouseType.ProductionKitchen),
            Warehouse.Create("WH-DAMAGED", "Damaged/Quarantine Zone", WarehouseType.DamagedQuarantine));
    }

    private async Task SeedCategoriesAsync(CancellationToken ct)
    {
        if (await context.Categories.AnyAsync(ct)) return;
        logger.LogInformation("Seeding categories...");
        context.Categories.AddRange(
            Category.Create("Beverages",  "مشروبات"),
            Category.Create("Hot Drinks", "مشروبات ساخنة"),
            Category.Create("Cold Drinks","مشروبات باردة"),
            Category.Create("Bakery",     "مخبوزات"),
            Category.Create("Snacks",     "وجبات خفيفة"),
            Category.Create("Dairy",      "ألبان"),
            Category.Create("Groceries",  "بقالة"),
            Category.Create("Fresh Food", "أطعمة طازجة"));
    }

    private async Task SeedSuppliersAsync(CancellationToken ct)
    {
        if (await context.Suppliers.AnyAsync(ct)) return;
        logger.LogInformation("Seeding suppliers...");
        context.Suppliers.AddRange(
            Supplier.Create("Saudi Beans Co.",       "300012345600003", 30),
            Supplier.Create("Fresh Bakery Supplies", "300022345600003", 15),
            Supplier.Create("Al-Rawabi Dairy",       "300032345600003", 30),
            Supplier.Create("National Foods Trading","300042345600003", 60));
    }

    private async Task SeedCustomersAsync(CancellationToken ct)
    {
        if (await context.Customers.AnyAsync(ct)) return;
        logger.LogInformation("Seeding customers...");
        context.Customers.AddRange(
            Customer.Create("Walk-in Customer", null, null),
            Customer.Create("Ahmed Al-Rashid",  "+966500000001", "ahmed@example.com"),
            Customer.Create("Lina Mokbel",      "+966500000002", "lina@example.com",  "310012345600003"),
            Customer.Create("Yasmin Al-Saud",   "+966500000003", "yasmin@example.com"),
            Customer.Create("Tariq Industries", "+966112223334", "billing@tariq.sa",  "310099887700003"));
    }

    private async Task SeedProductsAsync(CancellationToken ct)
    {
        if (await context.Products.AnyAsync(ct)) return;
        logger.LogInformation("Seeding products...");

        var hotDrinks  = await context.Categories.FirstAsync(c => c.Name == "Hot Drinks", ct);
        var coldDrinks = await context.Categories.FirstAsync(c => c.Name == "Cold Drinks", ct);
        var bakery     = await context.Categories.FirstAsync(c => c.Name == "Bakery", ct);
        var snacks     = await context.Categories.FirstAsync(c => c.Name == "Snacks", ct);
        var dairy      = await context.Categories.FirstAsync(c => c.Name == "Dairy", ct);

        var seed = new[]
        {
            Product.Create("SKU-1001", "6281234500011", "Espresso",        "إسبريسو",          hotDrinks.Id, 1.10m, 3.50m, "CUP"),
            Product.Create("SKU-1002", "6281234500028", "Cappuccino",      "كابتشينو",         hotDrinks.Id, 1.60m, 4.50m, "CUP"),
            Product.Create("SKU-1003", "6281234500035", "Latte",           "لاتيه",            hotDrinks.Id, 1.80m, 5.00m, "CUP"),
            Product.Create("SKU-1004", "6281234500042", "Americano",       "أمريكانو",         hotDrinks.Id, 1.20m, 4.00m, "CUP"),
            Product.Create("SKU-1005", "6281234500059", "Iced Coffee",     "قهوة مثلجة",       coldDrinks.Id,1.50m, 5.50m, "CUP"),
            Product.Create("SKU-1006", "6281234500066", "Iced Tea",        "شاي مثلج",         coldDrinks.Id,0.80m, 3.50m, "CUP"),
            Product.Create("SKU-2001", "6281234600015", "Croissant",       "كرواسون",          bakery.Id,    0.80m, 2.75m, "PCS"),
            Product.Create("SKU-2002", "6281234600022", "Chocolate Muffin","مافن شوكولاتة",    bakery.Id,    0.95m, 3.25m, "PCS"),
            Product.Create("SKU-2003", "6281234600039", "Cinnamon Roll",   "سينابون",          bakery.Id,    1.10m, 3.75m, "PCS"),
            Product.Create("SKU-3001", "6281234700019", "Potato Chips",    "شيبس",             snacks.Id,    0.50m, 1.50m, "PACK"),
            Product.Create("SKU-3002", "6281234700026", "Chocolate Bar",   "لوح شوكولاتة",     snacks.Id,    0.75m, 2.25m, "PCS"),
            Product.Create("SKU-4001", "6281234800013", "Whole Milk 1L",   "حليب كامل ١ لتر",  dairy.Id,     2.50m, 5.00m, "BTL"),
            Product.Create("SKU-4002", "6281234800020", "Yogurt 200g",     "زبادي ٢٠٠ جرام",   dairy.Id,     0.80m, 2.00m, "CUP"),
        };

        foreach (var p in seed) p.SetReorderLevels(reorderPoint: 20, min: 10, max: 200);
        context.Products.AddRange(seed);
    }

    // ---------- DEMO TRANSACTIONS ----------

    private async Task SeedStockBalancesAsync(CancellationToken ct)
    {
        if (await context.StockBalances.AnyAsync(ct)) return;
        logger.LogInformation("Seeding opening stock balances...");

        var products = await context.Products.ToListAsync(ct);
        var central = await context.Warehouses.FirstAsync(w => w.Code == "WH-CENTRAL", ct);
        var riyadh  = await context.Warehouses.FirstAsync(w => w.Code == "WH-BR-01", ct);
        var jeddah  = await context.Warehouses.FirstAsync(w => w.Code == "WH-BR-02", ct);

        foreach (var p in products)
        {
            var central1 = StockBalance.Create(p.Id, central.Id);
            central1.Increase(120m, p.CostPrice);
            context.StockBalances.Add(central1);

            var r1 = StockBalance.Create(p.Id, riyadh.Id);
            r1.Increase(40m, p.CostPrice);
            context.StockBalances.Add(r1);

            var j1 = StockBalance.Create(p.Id, jeddah.Id);
            j1.Increase(30m, p.CostPrice);
            context.StockBalances.Add(j1);

            context.StockMovements.Add(StockMovement.Create(
                p.Id, central.Id, StockMovementType.PurchaseReceipt,
                120m, p.CostPrice, "seed", refDocType: "OpeningBalance", reasonCode: "OPEN-BAL"));
            context.StockMovements.Add(StockMovement.Create(
                p.Id, riyadh.Id, StockMovementType.PurchaseReceipt,
                40m, p.CostPrice, "seed", refDocType: "OpeningBalance", reasonCode: "OPEN-BAL"));
            context.StockMovements.Add(StockMovement.Create(
                p.Id, jeddah.Id, StockMovementType.PurchaseReceipt,
                30m, p.CostPrice, "seed", refDocType: "OpeningBalance", reasonCode: "OPEN-BAL"));
        }
    }

    private async Task SeedPurchaseOrdersAsync(CancellationToken ct)
    {
        if (await context.PurchaseOrders.AnyAsync(ct)) return;
        logger.LogInformation("Seeding purchase orders...");

        var supplier  = await context.Suppliers.FirstAsync(s => s.Name == "Saudi Beans Co.", ct);
        var espresso  = await context.Products.FirstAsync(p => p.Sku == "SKU-1001", ct);
        var cappuccino= await context.Products.FirstAsync(p => p.Sku == "SKU-1002", ct);
        var latte     = await context.Products.FirstAsync(p => p.Sku == "SKU-1003", ct);

        var po1 = PurchaseOrder.Create("PO-2026-0001", supplier.Id, DateTime.UtcNow.AddDays(3));
        po1.AddLine(espresso.Id,   100m, 1.05m);
        po1.AddLine(cappuccino.Id,  80m, 1.55m);
        po1.AddLine(latte.Id,       60m, 1.75m);
        po1.Submit(); po1.Approve(); po1.MarkSent();

        var po2 = PurchaseOrder.Create("PO-2026-0002", supplier.Id, DateTime.UtcNow.AddDays(7));
        po2.AddLine(espresso.Id, 50m, 1.08m);

        context.PurchaseOrders.AddRange(po1, po2);
    }

    private async Task SeedGoodsReceiptNotesAsync(CancellationToken ct)
    {
        if (await context.GoodsReceiptNotes.AnyAsync(ct)) return;
        logger.LogInformation("Seeding goods receipt notes...");

        var central = await context.Warehouses.FirstAsync(w => w.Code == "WH-CENTRAL", ct);
        var po = await context.PurchaseOrders.Include(p => p.Lines)
            .FirstOrDefaultAsync(p => p.PoNumber == "PO-2026-0001", ct);
        if (po is null) return;

        var grn = GoodsReceiptNote.Create("GRN-2026-0001", GRNSourceType.Purchase, central.Id, "stock", po.Id);
        foreach (var line in po.Lines)
            grn.AddLine(line.ProductId, line.Quantity, line.Quantity, line.UnitCost);
        grn.Confirm("stock");
        context.GoodsReceiptNotes.Add(grn);
    }

    private async Task SeedGoodsIssueNotesAsync(CancellationToken ct)
    {
        if (await context.GoodsIssueNotes.AnyAsync(ct)) return;
        logger.LogInformation("Seeding goods issue notes...");

        var kitchen = await context.Warehouses.FirstAsync(w => w.Code == "WH-KITCHEN", ct);
        var milk = await context.Products.FirstAsync(p => p.Sku == "SKU-4001", ct);

        var gin = GoodsIssueNote.Create("GIN-2026-0001", GINSourceType.InternalConsumption, kitchen.Id, "KITCHEN-USE");
        gin.AddLine(milk.Id, 5m, milk.CostPrice);
        gin.Confirm();
        context.GoodsIssueNotes.Add(gin);
    }

    private async Task SeedShiftAndSalesAsync(CancellationToken ct)
    {
        if (await context.Orders.AnyAsync(ct)) return;
        logger.LogInformation("Seeding shift session and sales orders...");

        var riyadh = await context.Warehouses.FirstAsync(w => w.Code == "WH-BR-01", ct);
        var cashier = await context.Users.FirstOrDefaultAsync(u => u.Username == "cashier1", ct);
        var customer = await context.Customers.FirstAsync(c => c.Name == "Ahmed Al-Rashid", ct);

        var cashierId = cashier?.Id.ToString() ?? "cashier1";

        var shift = ShiftSession.Open(cashierId, riyadh.Id, openingFloat: 500m);
        context.ShiftSessions.Add(shift);

        var espresso  = await context.Products.FirstAsync(p => p.Sku == "SKU-1001", ct);
        var croissant = await context.Products.FirstAsync(p => p.Sku == "SKU-2001", ct);
        var muffin    = await context.Products.FirstAsync(p => p.Sku == "SKU-2002", ct);

        var order1 = Order.Create("ORD-2026-0001", shift.Id, riyadh.Id, "WalkIn", customer.Id);
        order1.AddLine(espresso.Id,  espresso.Name,  2m, espresso.SellingPrice, espresso.TaxRate);
        order1.AddLine(croissant.Id, croissant.Name, 1m, croissant.SellingPrice, croissant.TaxRate);
        order1.AddPayment(PaymentMethod.Cash, order1.TotalAmount);
        order1.Close(Guid.NewGuid());
        context.Orders.Add(order1);

        var order2 = Order.Create("ORD-2026-0002", shift.Id, riyadh.Id, "WalkIn");
        order2.AddLine(muffin.Id, muffin.Name, 3m, muffin.SellingPrice, muffin.TaxRate);
        order2.AddPayment(PaymentMethod.Card, order2.TotalAmount, "MADA-****-0421");
        order2.Close(Guid.NewGuid());
        context.Orders.Add(order2);

        var order3 = Order.Create("ORD-2026-0003", shift.Id, riyadh.Id, "WalkIn");
        order3.AddLine(espresso.Id, espresso.Name, 1m, espresso.SellingPrice, espresso.TaxRate);
        order3.Hold();
        context.Orders.Add(order3);
    }

    private async Task SeedInvoicesAsync(CancellationToken ct)
    {
        if (await context.Invoices.AnyAsync(ct)) return;
        logger.LogInformation("Seeding invoices...");

        var tariq = await context.Customers.FirstAsync(c => c.Name == "Tariq Industries", ct);
        var latte = await context.Products.FirstAsync(p => p.Sku == "SKU-1003", ct);
        var muffin = await context.Products.FirstAsync(p => p.Sku == "SKU-2002", ct);

        var inv = Invoice.Create("INV-2026-0001", InvoiceType.StandardB2B, customerId: tariq.Id);
        inv.AddLine(latte.Id,  "Latte (Catering)",  20m, latte.SellingPrice,  latte.TaxRate);
        inv.AddLine(muffin.Id, "Chocolate Muffin",  20m, muffin.SellingPrice, muffin.TaxRate);
        inv.Issue("BASE64-QR-PLACEHOLDER", Guid.NewGuid().ToString());
        context.Invoices.Add(inv);
    }

    private async Task SeedExpensesAsync(CancellationToken ct)
    {
        if (await context.Expenses.AnyAsync(ct)) return;
        logger.LogInformation("Seeding expenses...");
        context.Expenses.AddRange(
            Expense.Create("Rent",       12_000m, PaymentMethod.BankTransfer, DateTime.UtcNow.AddDays(-15), "Riyadh Branch", "Monthly lease"),
            Expense.Create("Utilities",   1_450m, PaymentMethod.BankTransfer, DateTime.UtcNow.AddDays(-10), "Riyadh Branch", "Electricity + water"),
            Expense.Create("Salaries",   38_000m, PaymentMethod.BankTransfer, DateTime.UtcNow.AddDays(-5),  "HQ",            "May payroll"),
            Expense.Create("Marketing",   2_300m, PaymentMethod.Card,         DateTime.UtcNow.AddDays(-2),  "HQ",            "Social ads"));
    }

    private async Task SeedPaymentAndReceiptOrdersAsync(CancellationToken ct)
    {
        if (!await context.PaymentOrders.AnyAsync(ct))
        {
            logger.LogInformation("Seeding payment orders...");
            var po1 = PaymentOrder.Create("PMT-2026-0001", "Saudi Beans Co.", 13_500m, PaymentMethod.BankTransfer, "PO-2026-0001");
            po1.Submit(); po1.Approve("manager"); po1.MarkPaid();
            var po2 = PaymentOrder.Create("PMT-2026-0002", "Al-Rawabi Dairy", 2_800m, PaymentMethod.BankTransfer);
            po2.Submit();
            context.PaymentOrders.AddRange(po1, po2);
        }

        if (!await context.ReceiptOrders.AnyAsync(ct))
        {
            logger.LogInformation("Seeding receipt orders...");
            var r1 = ReceiptOrder.Create("RCT-2026-0001", "Tariq Industries", 5_750m, PaymentMethod.BankTransfer, "INV-2026-0001");
            r1.Verify("accountant"); r1.Post();
            context.ReceiptOrders.Add(r1);
        }
    }

    private async Task SeedQRReceivingAsync(CancellationToken ct)
    {
        if (await context.QRReceivingSessions.AnyAsync(ct)) return;
        logger.LogInformation("Seeding QR receiving sessions...");
        var grn = await context.GoodsReceiptNotes.FirstOrDefaultAsync(ct);
        var session = QRReceivingSession.Create(
            qrCode: "POS-QR-" + Guid.NewGuid().ToString("N")[..12].ToUpperInvariant(),
            senderSignature: "WH-CENTRAL/stock",
            linkedGrnId: grn?.Id,
            expiryMinutes: 120);
        context.QRReceivingSessions.Add(session);
    }
}
