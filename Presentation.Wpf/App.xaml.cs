using Application.Contracts;
using Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Presentation.Wpf.ViewModels;
using System.Windows;

namespace Presentation.Wpf;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : System.Windows.Application
{
    private readonly ServiceProvider _serviceProvider;

    public App()
    {
        var services = new ServiceCollection();
        ConfigureServices(services);
        _serviceProvider = services.BuildServiceProvider();
    }

    private void ConfigureServices(IServiceCollection services)
    {
        // Repositories
        services.AddSingleton<ITaskRepository, InMemoryTaskRepository>();

        // ViewModels
        services.AddTransient<MainViewModel>();

        // Views
        services.AddSingleton<MainWindow>();
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var mainWindow = _serviceProvider.GetService<MainWindow>();
        mainWindow?.Show();
    }
}