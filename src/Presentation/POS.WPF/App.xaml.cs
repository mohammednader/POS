using Microsoft.Extensions.DependencyInjection;
using POS.WPF.ViewModels;
using System.Windows;
using Microsoft.Extensions.DependencyInjection.Extensions;
namespace POS.WPF;
public partial class App : System.Windows.Application
{
    public static IServiceProvider Services { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        var services = new ServiceCollection();
        POS.Application.DependencyInjection.AddApplication(services);
        services.AddTransient<MainViewModel>();
        services.AddTransient<SalesViewModel>();
        Services = services.BuildServiceProvider();
        base.OnStartup(e);
    }
}

