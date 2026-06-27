using POS.WPF.ViewModels;
using System.Windows.Controls;

namespace POS.WPF.Views;

public partial class ProductsPage : Page
{
    public ProductsPage()
    {
        InitializeComponent();
        DataContext = new ProductsViewModel();
    }
}
