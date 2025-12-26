using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using MRModManager.Core.Entities;
using MRModManager.Core.Interfaces;
using MRModManager.Infrastructure.Services;

namespace MRModManager.UI.ViewModels;

public partial class MainViewModel : ObservableObject {
    private readonly ModManagerService _modManagerService;
    private readonly IGameService _gameService;
    private readonly SymlinkDeploymentService _symlinkDeploymentService;

    [ObservableProperty] private ObservableCollection<Mod> _mods;
    [ObservableProperty] private string _statusMessage = "Ready";
    [ObservableProperty] private string _gamePath;

    public MainViewModel(
        ModManagerService modManagerService,
        IGameService gameService,
        SymlinkDeploymentService symlinkDeploymentService
    ) {
        _modManagerService = modManagerService;
        _gameService = gameService;
        _symlinkDeploymentService = symlinkDeploymentService;

        Mods = new ObservableCollection<Mod>(_modManagerService.InstalledMods);

        InitializeAsync();
    }

    private async void InitializeAsync() {
        StatusMessage = "Searching for game...";

        string? path = await _gameService.FindGamePathAsync();

        if (path != null) {
            GamePath = path;
            StatusMessage = "Game found.";
        }
        else {
            StatusMessage = "Game not found. Please set the game path manually.";
        }
    }

    [RelayCommand] private async Task ImportModAsync() { }

    public async Task ImportModFromFileAsync(string filePath) {
        try {
            StatusMessage = "Importing mod...";
            Mod mod = await _modManagerService.ImportModAsync(filePath);
            Mods.Add(mod);
            StatusMessage = $"Mod '{mod.Name}' imported successfully.";
        }
        catch (Exception e) {
            StatusMessage = $"Error: {e.Message}";
        }
    }

    [RelayCommand]
    private void DeployMods() {
        if (string.IsNullOrEmpty(GamePath)) {
            StatusMessage = "Error: Game path is not set.";

            return;
        }

        try {
            StatusMessage = "Deploying mods...";
            _symlinkDeploymentService.Deploy([..Mods,], GamePath);
            StatusMessage = "Mods deployed successfully.";
        }
        catch (Exception e) {
            StatusMessage = $"Deploy Error: {e.Message}";
        }
    }

    [RelayCommand] private async void ToggleMod(Mod mod) { }
}
