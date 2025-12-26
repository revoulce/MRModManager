using System;

using Windows.Storage;
using Windows.Storage.Pickers;

using Microsoft.UI.Xaml;

using MRModManager.UI.ViewModels;

using WinRT.Interop;

namespace MRModManager.UI;

public sealed partial class MainWindow : Window {
    public MainViewModel ViewModel { get; }

    public MainWindow() {
        InitializeComponent();

        ViewModel = App.Current.Services.GetService(typeof(MainViewModel)) as MainViewModel;

        Title = "Marvel Rivals Mod Manager v0.1";
    }

    private async void OnImportClick(object sender, RoutedEventArgs e) {
        var picker = new FileOpenPicker();

        IntPtr hWnd = WindowNative.GetWindowHandle(this);
        InitializeWithWindow.Initialize(picker, hWnd);

        picker.ViewMode = PickerViewMode.List;
        picker.SuggestedStartLocation = PickerLocationId.Downloads;
        picker.FileTypeFilter.Add(".zip");
        picker.FileTypeFilter.Add(".rar");
        picker.FileTypeFilter.Add(".7z");

        StorageFile? file = await picker.PickSingleFileAsync();

        if (file != null) {
            await ViewModel.ImportModFromFileAsync(file.Path);
        }
    }
}
