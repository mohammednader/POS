using POS.WPF.ViewModels;
using System.Windows.Controls;

namespace POS.WPF.Views;

public partial class PurchasesPage : Page
{
    public PurchasesPage()
    {
        InitializeComponent();
        DataContext = new PurchasesViewModel();
    }
}
