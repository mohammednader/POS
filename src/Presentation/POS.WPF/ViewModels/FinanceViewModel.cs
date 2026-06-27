using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using POS.WPF.Models;
using System.Collections.ObjectModel;

namespace POS.WPF.ViewModels;

public partial class FinanceViewModel : ObservableObject
{
    [ObservableProperty] private PaymentOrderItem? _selectedPaymentOrder;
    [ObservableProperty] private ReceiptOrderItem? _selectedReceiptOrder;
    [ObservableProperty] private string _statusMessage = string.Empty;

    public ObservableCollection<PaymentOrderItem> PaymentOrders { get; } = new();
    public ObservableCollection<ReceiptOrderItem> ReceiptOrders { get; } = new();

    public FinanceViewModel()
    {
        PaymentOrders.Add(new PaymentOrderItem { Id = Guid.NewGuid(), OrderNumber = "PMT-2001", Payee = "Roastery Co.", Amount = 1240m, CreatedAt = DateTime.Today.AddDays(-2), Status = "Approved", Method = "BankTransfer" });
        PaymentOrders.Add(new PaymentOrderItem { Id = Guid.NewGuid(), OrderNumber = "PMT-2002", Payee = "Electric Co.", Amount = 320m, CreatedAt = DateTime.Today.AddDays(-1), Status = "Submitted", Method = "Cash" });
        ReceiptOrders.Add(new ReceiptOrderItem { Id = Guid.NewGuid(), OrderNumber = "RCT-3001", Payer = "B2B Customer A", Amount = 870m, CreatedAt = DateTime.Today.AddDays(-1), Status = "Posted", Method = "Card" });
        ReceiptOrders.Add(new ReceiptOrderItem { Id = Guid.NewGuid(), OrderNumber = "RCT-3002", Payer = "B2B Customer B", Amount = 410m, CreatedAt = DateTime.Today, Status = "Draft", Method = "Cash" });
    }

    [RelayCommand]
    private void CreatePaymentOrder()
    {
        var p = new PaymentOrderItem
        {
            Id = Guid.NewGuid(),
            OrderNumber = $"PMT-{2000 + PaymentOrders.Count + 1}",
            Payee = "(New Payee)",
            Amount = 0m,
            CreatedAt = DateTime.Now,
            Status = "Draft",
            Method = "Cash"
        };
        PaymentOrders.Add(p);
        SelectedPaymentOrder = p;
        StatusMessage = $"Created {p.OrderNumber}";
    }

    [RelayCommand]
    private void CreateReceiptOrder()
    {
        var r = new ReceiptOrderItem
        {
            Id = Guid.NewGuid(),
            OrderNumber = $"RCT-{3000 + ReceiptOrders.Count + 1}",
            Payer = "(New Payer)",
            Amount = 0m,
            CreatedAt = DateTime.Now,
            Status = "Draft",
            Method = "Cash"
        };
        ReceiptOrders.Add(r);
        SelectedReceiptOrder = r;
        StatusMessage = $"Created {r.OrderNumber}";
    }

    [RelayCommand]
    private void ApprovePaymentOrder()
    {
        if (SelectedPaymentOrder == null) return;
        SelectedPaymentOrder.Status = "Approved";
        StatusMessage = $"Approved {SelectedPaymentOrder.OrderNumber}";
    }
}
