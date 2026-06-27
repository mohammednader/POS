using POS.WPF.ViewModels;
using System.Windows.Controls;

namespace POS.WPF.Views;

public partial class SuppliersPage : Page
{
    public SuppliersPage()
    {
        InitializeComponent();
        DataContext = new SuppliersViewModel();
    }
}
