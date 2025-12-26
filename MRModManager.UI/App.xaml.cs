using System;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;

using MRModManager.Core.Interfaces;
using MRModManager.Infrastructure.Services;
using MRModManager.UI.ViewModels;

namespace MRModManager.UI;

public partial class App : Application {
    private Window? _window;

    public App() {
        InitializeComponent();

        var services = new ServiceCollection();

        services.AddSingleton<IGameService, SteamGameService>();
        services.AddSingleton<SymlinkDeploymentService>();
        services.AddSingleton<ModManagerService>();

        services.AddTransient<MainViewModel>();

        Services = services.BuildServiceProvider();
    }

    public IServiceProvider Services { get; }
    public new static App Current => (App)Application.Current;

    protected override void OnLaunched(LaunchActivatedEventArgs args) {
        _window = new MainWindow();
        _window.Activate();
    }
}
