using POS.WPF.ViewModels;
using System.Windows.Controls;

namespace POS.WPF.Views;

public partial class QRReceivingPage : Page
{
    public QRReceivingPage()
    {
        InitializeComponent();
        DataContext = new QRReceivingViewModel();
    }
}
