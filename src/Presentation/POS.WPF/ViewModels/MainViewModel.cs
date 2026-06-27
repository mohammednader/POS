using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using POS.Application.Modules.Sales.Commands.CreateOrder;
namespace POS.WPF.ViewModels;
public partial class MainViewModel(IMediator mediator) : ObservableObject
{
    [ObservableProperty] private string _statusMessage = "Ready";
    [ObservableProperty] private Guid _currentOrderId;

    [RelayCommand]
    private async Task StartNewOrder()
    {
        StatusMessage = "Creating new order...";
        var shiftId = Guid.NewGuid();
        var warehouseId = Guid.NewGuid();
        CurrentOrderId = await mediator.Send(new CreateOrderCommand(shiftId, warehouseId));
        StatusMessage = $"Order {CurrentOrderId} created";
    }
}
