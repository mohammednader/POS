namespace POS.Domain.Common;

public static class Permissions
{
    public const string Sales_View    = "Sales.View";
    public const string Sales_Create  = "Sales.Create";
    public const string Sales_Void    = "Sales.Void";
    public const string Sales_Refund  = "Sales.Refund";

    public const string Products_View   = "Products.View";
    public const string Products_Manage = "Products.Manage";

    public const string Inventory_View   = "Inventory.View";
    public const string Inventory_Adjust = "Inventory.Adjust";
    public const string Inventory_Transfer = "Inventory.Transfer";

    public const string Purchases_View   = "Purchases.View";
    public const string Purchases_Manage = "Purchases.Manage";
    public const string Purchases_Approve = "Purchases.Approve";

    public const string Customers_View   = "Customers.View";
    public const string Customers_Manage = "Customers.Manage";

    public const string Suppliers_View   = "Suppliers.View";
    public const string Suppliers_Manage = "Suppliers.Manage";

    public const string Warehouses_View   = "Warehouses.View";
    public const string Warehouses_Manage = "Warehouses.Manage";

    public const string Invoices_View   = "Invoices.View";
    public const string Invoices_Manage = "Invoices.Manage";

    public const string Expenses_View   = "Expenses.View";
    public const string Expenses_Manage = "Expenses.Manage";

    public const string Finance_Payments  = "Finance.Payments";
    public const string Finance_Receipts  = "Finance.Receipts";
    public const string Finance_Approve   = "Finance.Approve";

    public const string Reports_View    = "Reports.View";
    public const string Reports_Export  = "Reports.Export";

    public const string Audit_View      = "Audit.View";

    public const string Users_View    = "Users.View";
    public const string Users_Manage  = "Users.Manage";

    public const string Shifts_Open   = "Shifts.Open";
    public const string Shifts_Close  = "Shifts.Close";

    public static IReadOnlyList<string> All { get; } = typeof(Permissions)
        .GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)
        .Where(f => f.IsLiteral && f.FieldType == typeof(string))
        .Select(f => (string)f.GetRawConstantValue()!)
        .ToList();
}

public static class Roles
{
    public const string Administrator = "Administrator";
    public const string Manager       = "Manager";
    public const string Cashier       = "Cashier";
    public const string StockKeeper   = "StockKeeper";
    public const string Accountant    = "Accountant";
}
