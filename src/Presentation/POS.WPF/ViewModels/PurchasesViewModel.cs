using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using POS.WPF.Models;
using System.Collections.ObjectModel;

namespace POS.WPF.ViewModels;

public partial class PurchasesViewModel : ObservableObject
{
    [ObservableProperty] private SupplierItem? _selectedSupplier;
    [ObservableProperty] private PurchaseOrderItem? _selectedPurchaseOrder;
    [ObservableProperty] private string _statusMessage = string.Empty;

    public ObservableCollection<PurchaseOrderItem> PurchaseOrders { get; } = new();
    public ObservableCollection<SupplierItem> Suppliers { get; } = new();

    public PurchasesViewModel()
    {
        LoadPurchaseOrders();
        Suppliers.Add(new SupplierItem { Id = Guid.NewGuid(), Code = "SUP-001", Name = "Roastery Co." });
        Suppliers.Add(new SupplierItem { Id = Guid.NewGuid(), Code = "SUP-002", Name = "Bakery Supplies Ltd." });
        Suppliers.Add(new SupplierItem { Id = Guid.NewGuid(), Code = "SUP-003", Name = "Beverage Distributors" });
    }

    [RelayCommand]
    private void LoadPurchaseOrders()
    {
        PurchaseOrders.Clear();
        PurchaseOrders.Add(new PurchaseOrderItem { Id = Guid.NewGuid(), PoNumber = "PO-1001", Supplier = "Roastery Co.", CreatedAt = DateTime.Today.AddDays(-3), TotalAmount = 1240.00m, Status = "Approved" });
        PurchaseOrders.Add(new PurchaseOrderItem { Id = Guid.NewGuid(), PoNumber = "PO-1002", Supplier = "Bakery Supplies Ltd.", CreatedAt = DateTime.Today.AddDays(-1), TotalAmount = 510.50m, Status = "Submitted" });
        PurchaseOrders.Add(new PurchaseOrderItem { Id = Guid.NewGuid(), PoNumber = "PO-1003", Supplier = "Beverage Distributors", CreatedAt = DateTime.Today, TotalAmount = 0m, Status = "Draft" });
        StatusMessage = $"Loaded {PurchaseOrders.Count} purchase orders";
    }

    [RelayCommand]
    private void CreatePO()
    {
        var po = new PurchaseOrderItem
        {
            Id = Guid.NewGuid(),
            PoNumber = $"PO-{1000 + PurchaseOrders.Count + 1}",
            Supplier = SelectedSupplier?.Name ?? "(Unassigned)",
            CreatedAt = DateTime.Now,
            TotalAmount = 0m,
            Status = "Draft"
        };
        PurchaseOrders.Add(po);
        SelectedPurchaseOrder = po;
        StatusMessage = $"Created {po.PoNumber}";
    }

    [RelayCommand]
    private void ApprovePO()
    {
        if (SelectedPurchaseOrder == null) return;
        SelectedPurchaseOrder.Status = "Approved";
        StatusMessage = $"Approved {SelectedPurchaseOrder.PoNumber}";
    }
}
