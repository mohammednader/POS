using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace POS.WPF.ViewModels;

public partial class CustomersViewModel : ObservableObject
{
    [ObservableProperty] private string _searchTerm = string.Empty;
    [ObservableProperty] private string _newName = string.Empty;
    [ObservableProperty] private string _newPhone = string.Empty;
    [ObservableProperty] private string _newEmail = string.Empty;
    [ObservableProperty] private string _statusMessage = string.Empty;

    public ObservableCollection<CustomerListItem> Customers { get; } = new();

    public CustomersViewModel()
    {
        Customers.Add(new CustomerListItem { Id = Guid.NewGuid(), Name = "Ahmed Al-Rashid", Phone = "+966500000001", CustomerTier = "Retail", CreditBalance = 0 });
        Customers.Add(new CustomerListItem { Id = Guid.NewGuid(), Name = "Lina Mokbel", Phone = "+966500000002", CustomerTier = "Wholesale", CreditBalance = 1500 });
    }

    [RelayCommand]
    private void AddCustomer()
    {
        if (string.IsNullOrWhiteSpace(NewName))
        {
            StatusMessage = "Name required.";
            return;
        }
        Customers.Insert(0, new CustomerListItem
        {
            Id = Guid.NewGuid(),
            Name = NewName,
            Phone = NewPhone,
            Email = NewEmail,
            CustomerTier = "Retail",
            CreditBalance = 0
        });
        NewName = string.Empty;
        NewPhone = string.Empty;
        NewEmail = string.Empty;
        StatusMessage = "Customer added.";
    }
}

public class CustomerListItem
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string CustomerTier { get; set; } = "Retail";
    public decimal CreditBalance { get; set; }
}
