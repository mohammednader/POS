using POS.WPF.ViewModels;
using System.Windows.Controls;

namespace POS.WPF.Views;

public partial class ReportsPage : Page
{
    public ReportsPage()
    {
        InitializeComponent();
        DataContext = new ReportsViewModel();
    }
}
