using POS.WPF.ViewModels;
using System.Windows.Controls;

namespace POS.WPF.Views;

public partial class ExpensesPage : Page
{
    public ExpensesPage()
    {
        InitializeComponent();
        DataContext = new ExpensesViewModel();
    }
}
