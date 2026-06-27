using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace POS.WPF.ViewModels;

public partial class ExpensesViewModel : ObservableObject
{
    [ObservableProperty] private string _newCategory = string.Empty;
    [ObservableProperty] private string _newCostCenter = string.Empty;
    [ObservableProperty] private decimal _newAmount;
    [ObservableProperty] private string _newNotes = string.Empty;
    [ObservableProperty] private string _statusMessage = string.Empty;

    public ObservableCollection<ExpenseListItem> Expenses { get; } = new();

    public ExpensesViewModel()
    {
        LoadSampleExpenses();
    }

    [RelayCommand]
    private void AddExpense()
    {
        if (string.IsNullOrWhiteSpace(NewCategory) || NewAmount <= 0)
        {
            StatusMessage = "Category and positive amount are required.";
            return;
        }

        Expenses.Insert(0, new ExpenseListItem
        {
            Id = Guid.NewGuid(),
            Category = NewCategory,
            CostCenter = NewCostCenter,
            Amount = NewAmount,
            Notes = NewNotes,
            ExpenseDate = DateTime.Now
        });

        NewCategory = string.Empty;
        NewCostCenter = string.Empty;
        NewAmount = 0;
        NewNotes = string.Empty;
        StatusMessage = "Expense added.";
    }

    private void LoadSampleExpenses()
    {
        Expenses.Add(new ExpenseListItem { Id = Guid.NewGuid(), Category = "Rent", Amount = 8500, ExpenseDate = DateTime.Today.AddDays(-2) });
        Expenses.Add(new ExpenseListItem { Id = Guid.NewGuid(), Category = "Utilities", Amount = 1240, ExpenseDate = DateTime.Today.AddDays(-1) });
        Expenses.Add(new ExpenseListItem { Id = Guid.NewGuid(), Category = "Maintenance", Amount = 320, ExpenseDate = DateTime.Today });
    }
}

public class ExpenseListItem
{
    public Guid Id { get; set; }
    public string Category { get; set; } = string.Empty;
    public string? CostCenter { get; set; }
    public decimal Amount { get; set; }
    public string? Notes { get; set; }
    public DateTime ExpenseDate { get; set; }
}
