using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using EquipmentBorrowing.Application.Interfaces;
using EquipmentBorrowing.Desktop.Services;
using EquipmentBorrowing.Desktop.ViewModels;
using EquipmentBorrowing.Desktop.Views;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Net.Http;

namespace EquipmentBorrowing.Desktop;

public partial class App : Avalonia.Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var services = new ServiceCollection();

            var apiUrl = Environment.GetEnvironmentVariable("EQUIPMENT_BORROWING_API_URL")
                ?? "http://127.0.0.1:51895/";
            services.AddSingleton(_ => new HttpClient
            {
                BaseAddress = new Uri(apiUrl.TrimEnd('/') + "/api/v1/"),
                Timeout = TimeSpan.FromSeconds(15)
            });
            services.AddSingleton<IEquipmentBorrowingOperations, HttpEquipmentBorrowingOperations>();
            services.AddTransient<MainWindowViewModel>();

            var provider = services.BuildServiceProvider(
                new ServiceProviderOptions
                {
                    ValidateScopes = true,
                    ValidateOnBuild = true
                });

            desktop.Exit += (_, _) => provider.Dispose();

            desktop.MainWindow = new MainWindow
            {
                DataContext = provider.GetRequiredService<MainWindowViewModel>()
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}