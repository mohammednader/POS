using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using POS.WPF.Models;
using System.Collections.ObjectModel;

namespace POS.WPF.ViewModels;

public partial class InventoryViewModel : ObservableObject
{
    [ObservableProperty] private WarehouseItem? _selectedWarehouse;
    [ObservableProperty] private StockBalanceItem? _selectedItem;
    [ObservableProperty] private string _filterText = string.Empty;
    [ObservableProperty] private string _statusMessage = string.Empty;

    public ObservableCollection<WarehouseItem> Warehouses { get; } = new();
    public ObservableCollection<StockBalanceItem> StockBalances { get; } = new();

    public InventoryViewModel()
    {
        Warehouses.Add(new WarehouseItem { Id = Guid.NewGuid(), Code = "WH-MAIN", Name = "Main Warehouse" });
        Warehouses.Add(new WarehouseItem { Id = Guid.NewGuid(), Code = "WH-CAFE", Name = "Cafe Front" });
        Warehouses.Add(new WarehouseItem { Id = Guid.NewGuid(), Code = "WH-BACK", Name = "Back of House" });
        SelectedWarehouse = Warehouses[0];
        LoadStock();
    }

    [RelayCommand]
    private void LoadStock()
    {
        StockBalances.Clear();
        var wh = SelectedWarehouse?.Name ?? "Main Warehouse";
        var rows = new[]
        {
            new StockBalanceItem { ProductId = Guid.NewGuid(), Sku = "SKU-0001", ProductName = "Espresso Beans 1kg", Warehouse = wh, QtyOnHand = 120, QtyReserved = 12 },
            new StockBalanceItem { ProductId = Guid.NewGuid(), Sku = "SKU-0002", ProductName = "Milk Carton 1L", Warehouse = wh, QtyOnHand = 90, QtyReserved = 5 },
            new StockBalanceItem { ProductId = Guid.NewGuid(), Sku = "SKU-0003", ProductName = "Croissant", Warehouse = wh, QtyOnHand = 40, QtyReserved = 0 },
            new StockBalanceItem { ProductId = Guid.NewGuid(), Sku = "SKU-0004", ProductName = "Sugar 1kg", Warehouse = wh, QtyOnHand = 60, QtyReserved = 0 },
            new StockBalanceItem { ProductId = Guid.NewGuid(), Sku = "SKU-0005", ProductName = "Mineral Water 500ml", Warehouse = wh, QtyOnHand = 200, QtyReserved = 24 },
        };
        foreach (var r in rows)
        {
            if (string.IsNullOrWhiteSpace(FilterText) ||
                r.ProductName.Contains(FilterText, StringComparison.OrdinalIgnoreCase) ||
                r.Sku.Contains(FilterText, StringComparison.OrdinalIgnoreCase))
            {
                StockBalances.Add(r);
            }
        }
        StatusMessage = $"Stock loaded for {wh} ({StockBalances.Count})";
    }

    [RelayCommand]
    private void ReceiveGoods()
    {
        if (SelectedItem == null) return;
        SelectedItem.QtyOnHand += 10;
        StatusMessage = $"Received +10 of {SelectedItem.ProductName}";
    }

    [RelayCommand]
    private void IssueGoods()
    {
        if (SelectedItem == null) return;
        if (SelectedItem.QtyAvailable >= 1)
        {
            SelectedItem.QtyOnHand -= 1;
            StatusMessage = $"Issued -1 of {SelectedItem.ProductName}";
        }
        else
        {
            StatusMessage = "Not enough available stock.";
        }
    }

    [RelayCommand]
    private void TransferStock()
    {
        if (SelectedItem == null) return;
        StatusMessage = $"Transfer 5 units of {SelectedItem.ProductName} (mock).";
    }

    [RelayCommand]
    private void AdjustStock()
    {
        if (SelectedItem == null) return;
        StatusMessage = $"Adjustment posted for {SelectedItem.ProductName} (mock).";
    }
}
