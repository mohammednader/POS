using POS.WPF.ViewModels;
using System.Windows.Controls;

namespace POS.WPF.Views;

public partial class FinancePage : Page
{
    public FinancePage()
    {
        InitializeComponent();
        DataContext = new FinanceViewModel();
    }
}
