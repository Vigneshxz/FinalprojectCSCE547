
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using MinorProject7.Desktop.ViewModels;
using MinorProject7.Desktop.Views;
using System;
using System.Net.Http;
using MinorProject7.Desktop.Services;

namespace MinorProject7.Desktop;

public partial class App : Application
{
    private static readonly HttpClient ApiClient = new()
    {
        BaseAddress = new Uri("http://localhost:5199/")
    };

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainViewModel(new FitnessApiClient(ApiClient))
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
