using System;
using System.Net.Http;
using EquipmentBorrowing.Desktop.Services;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using EquipmentBorrowing.Desktop.ViewModels;
using EquipmentBorrowing.Desktop.Views;
using Microsoft.Extensions.DependencyInjection;

namespace EquipmentBorrowing.Desktop;

public partial class App : Avalonia.Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var services = new ServiceCollection();
            var root = Environment.GetEnvironmentVariable("EQUIPMENT_BORROWING_API_URL") ?? "http://localhost:5085";
            services.AddSingleton(_ => new HttpClient
            {
                BaseAddress = new Uri(root.TrimEnd('/') + "/api/v1/"),
                Timeout = TimeSpan.FromSeconds(15)
            });
            services.AddSingleton<EquipmentBorrowingApiClient>();
            services.AddSingleton<Lab4ViewModel>();
            var provider = services.BuildServiceProvider();
            desktop.Exit += (_, _) => provider.Dispose();

            var vm = provider.GetRequiredService<Lab4ViewModel>();
            var window = new MainWindow { DataContext = vm };
            window.Opened += async (_, _) => await vm.RefreshCommand.ExecuteAsync(null);
            desktop.MainWindow = window;
        }

        base.OnFrameworkInitializationCompleted();
    }
}