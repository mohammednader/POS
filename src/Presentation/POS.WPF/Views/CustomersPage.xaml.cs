using POS.WPF.ViewModels;
using System.Windows.Controls;

namespace POS.WPF.Views;

public partial class CustomersPage : Page
{
    public CustomersPage()
    {
        InitializeComponent();
        DataContext = new CustomersViewModel();
    }
}
