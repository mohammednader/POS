using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using POS.Application.Modules.Sales.Commands.AddOrderLine;
using POS.Application.Modules.Sales.Commands.CloseOrder;
using System.Collections.ObjectModel;
namespace POS.WPF.ViewModels;
public partial class SalesViewModel(IMediator mediator) : ObservableObject
{
    [ObservableProperty] private Guid _currentOrderId;
    [ObservableProperty] private decimal _orderTotal;
    public ObservableCollection<OrderLineItem> OrderLines { get; } = new();

    [RelayCommand]
    private async Task AddLineItem(OrderLineItem item)
    {
        await mediator.Send(new AddOrderLineCommand(
            CurrentOrderId, item.ProductId, item.ProductName,
            item.Quantity, item.UnitPrice, item.TaxRate));
        OrderLines.Add(item);
        OrderTotal = OrderLines.Sum(l => l.Quantity * l.UnitPrice);
    }

    [RelayCommand]
    private async Task CloseCurrentOrder()
    {
        var invoiceId = await mediator.Send(new CloseOrderCommand(CurrentOrderId));
        OrderLines.Clear();
        OrderTotal = 0;
    }
}

public partial class OrderLineItem : ObservableObject
{
    public Guid ProductId { get; set; }
    [ObservableProperty] private string _productName = string.Empty;
    [ObservableProperty] private decimal _quantity;
    [ObservableProperty] private decimal _unitPrice;
    public decimal TaxRate { get; set; } = 0.15m;
}
