using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using POS.WPF.Models;
using System.Collections.ObjectModel;

namespace POS.WPF.ViewModels;

public partial class ProductsViewModel : ObservableObject
{
    [ObservableProperty] private string _searchTerm = string.Empty;
    [ObservableProperty] private ProductListItem? _selectedProduct;
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private string _statusMessage = string.Empty;

    public ObservableCollection<ProductListItem> Products { get; } = new();

    public ProductsViewModel()
    {
    }

    [RelayCommand]
    private void LoadProducts()
    {
        IsLoading = true;
        Products.Clear();
        var samples = new[]
        {
            new ProductListItem { Id = Guid.NewGuid(), Sku = "SKU-0001", Name = "Espresso", Category = "Beverages", Price = 3.50m, Cost = 1.10m, StockOnHand = 120 },
            new ProductListItem { Id = Guid.NewGuid(), Sku = "SKU-0002", Name = "Cappuccino", Category = "Beverages", Price = 4.50m, Cost = 1.60m, StockOnHand = 90 },
            new ProductListItem { Id = Guid.NewGuid(), Sku = "SKU-0003", Name = "Croissant", Category = "Bakery", Price = 2.75m, Cost = 0.80m, StockOnHand = 40 },
            new ProductListItem { Id = Guid.NewGuid(), Sku = "SKU-0004", Name = "Cheesecake", Category = "Bakery", Price = 5.25m, Cost = 2.00m, StockOnHand = 18 },
            new ProductListItem { Id = Guid.NewGuid(), Sku = "SKU-0005", Name = "Mineral Water", Category = "Beverages", Price = 1.50m, Cost = 0.30m, StockOnHand = 200 },
        };
        foreach (var p in samples)
        {
            if (string.IsNullOrWhiteSpace(SearchTerm) ||
                p.Name.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                p.Sku.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase))
            {
                Products.Add(p);
            }
        }
        IsLoading = false;
        StatusMessage = $"Loaded {Products.Count} products";
    }

    [RelayCommand]
    private void AddProduct()
    {
        var p = new ProductListItem
        {
            Id = Guid.NewGuid(),
            Sku = $"SKU-{Products.Count + 1:D4}",
            Name = "New Product",
            Category = "General",
            Price = 0m,
            Cost = 0m,
            StockOnHand = 0
        };
        Products.Add(p);
        SelectedProduct = p;
        StatusMessage = "Added new product (edit details).";
    }

    [RelayCommand]
    private void EditPrice()
    {
        if (SelectedProduct == null) return;
        SelectedProduct.Price = Math.Round(SelectedProduct.Price * 1.05m, 2);
        StatusMessage = $"Price updated for {SelectedProduct.Name}.";
    }
}
