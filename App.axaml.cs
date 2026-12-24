using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

using QrCatalogGenerator.Services.Settings;
using QrCatalogGenerator.Services.Theme;
using QrCatalogGenerator.ViewModels;
using QrCatalogGenerator.Views;

namespace QrCatalogGenerator;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is
            IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Load persisted application preferences.
            var settingsService = new SettingsService();

            var settings = settingsService.Load();

            // Apply the selected theme before displaying the window.
            var themeService = new ThemeService();

            themeService.Apply(settings);

            // Create the main window and its ViewModel.
            var viewModel = new MainWindowViewModel(
                settingsService,
                themeService,
                settings);

            desktop.MainWindow = new MainWindow
            {
                DataContext = viewModel
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}