using POS.WPF.Views;
using System.Windows;

namespace POS.WPF;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        MainFrame.Navigate(new SalesPage());
    }

    private void NavSales_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new SalesPage());
    private void NavProducts_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new ProductsPage());
    private void NavPurchases_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new PurchasesPage());
    private void NavInventory_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new InventoryPage());
    private void NavReports_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new ReportsPage());
    private void NavFinance_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new FinancePage());
    private void NavExpenses_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new ExpensesPage());
    private void NavQR_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new QRReceivingPage());
    private void NavCustomers_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new CustomersPage());
    private void NavSuppliers_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new SuppliersPage());
}
