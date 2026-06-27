using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace POS.WPF.ViewModels;

public partial class SuppliersViewModel : ObservableObject
{
    [ObservableProperty] private string _newName = string.Empty;
    [ObservableProperty] private string _newTaxNumber = string.Empty;
    [ObservableProperty] private int _newPaymentTermsDays = 30;
    [ObservableProperty] private string _statusMessage = string.Empty;

    public ObservableCollection<SupplierListItem> Suppliers { get; } = new();

    public SuppliersViewModel()
    {
        Suppliers.Add(new SupplierListItem { Id = Guid.NewGuid(), Name = "Saudi Beans Co.", PaymentTermsDays = 30, OutstandingBalance = 4500 });
        Suppliers.Add(new SupplierListItem { Id = Guid.NewGuid(), Name = "Fresh Bakery Supplies", PaymentTermsDays = 15, OutstandingBalance = 0 });
    }

    [RelayCommand]
    private void AddSupplier()
    {
        if (string.IsNullOrWhiteSpace(NewName))
        {
            StatusMessage = "Name required.";
            return;
        }
        Suppliers.Insert(0, new SupplierListItem
        {
            Id = Guid.NewGuid(),
            Name = NewName,
            TaxNumber = NewTaxNumber,
            PaymentTermsDays = NewPaymentTermsDays,
            OutstandingBalance = 0
        });
        NewName = string.Empty;
        NewTaxNumber = string.Empty;
        StatusMessage = "Supplier added.";
    }
}

public class SupplierListItem
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? TaxNumber { get; set; }
    public int PaymentTermsDays { get; set; }
    public decimal OutstandingBalance { get; set; }
}
