using POS.WPF.ViewModels;
using System.Windows.Controls;

namespace POS.WPF.Views;

public partial class InventoryPage : Page
{
    public InventoryPage()
    {
        InitializeComponent();
        DataContext = new InventoryViewModel();
    }
}
