using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using POS.WPF.Models;
using System.Collections.ObjectModel;

namespace POS.WPF.ViewModels;

public partial class ReportsViewModel : ObservableObject
{
    [ObservableProperty] private DateTime _selectedDate = DateTime.Today;
    [ObservableProperty] private Guid _selectedWarehouseId;
    [ObservableProperty] private DailyReportData _dailyReportData = new();
    [ObservableProperty] private string _statusMessage = string.Empty;

    public ObservableCollection<WarehouseItem> Warehouses { get; } = new();
    public ObservableCollection<TopProductItem> TopProducts { get; } = new();

    public ReportsViewModel()
    {
        Warehouses.Add(new WarehouseItem { Id = Guid.NewGuid(), Code = "WH-MAIN", Name = "Main Warehouse" });
        Warehouses.Add(new WarehouseItem { Id = Guid.NewGuid(), Code = "WH-CAFE", Name = "Cafe Front" });
        SelectedWarehouseId = Warehouses[0].Id;
        LoadReport();
    }

    [RelayCommand]
    private void LoadReport()
    {
        DailyReportData = new DailyReportData
        {
            TotalSales = 4_532.75m,
            CashSales = 1_812.30m,
            CardSales = 2_720.45m,
            TotalTax = 591.20m,
            TotalDiscount = 122.50m,
            OrderCount = 87,
            AverageOrder = 52.10m
        };

        TopProducts.Clear();
        TopProducts.Add(new TopProductItem { Name = "Cappuccino", QuantitySold = 64, Revenue = 288.00m });
        TopProducts.Add(new TopProductItem { Name = "Espresso", QuantitySold = 51, Revenue = 178.50m });
        TopProducts.Add(new TopProductItem { Name = "Croissant", QuantitySold = 42, Revenue = 115.50m });
        TopProducts.Add(new TopProductItem { Name = "Cheesecake", QuantitySold = 18, Revenue = 94.50m });
        TopProducts.Add(new TopProductItem { Name = "Mineral Water", QuantitySold = 60, Revenue = 90.00m });

        StatusMessage = $"Report for {SelectedDate:yyyy-MM-dd} loaded.";
    }
}
