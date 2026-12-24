using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

using QrCatalogGenerator.Services.Settings;
using QrCatalogGenerator.Services.Theme;
using QrCatalogGenerator.ViewModels;
using QrCatalogGenerator.Views;

namespace QrCatalogGenerator;

/// Represents the Avalonia application and initializes its desktop lifetime,
/// application services, settings, theme, and main window.
public partial class App : Application
{
    /// Loads the Avalonia XAML resources associated with the application.
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    /// Configures desktop application services, loads user settings,
    /// applies the theme, and creates the main application window.
    public override void OnFrameworkInitializationCompleted()
    {
		if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
		{
		    var settingsService = new SettingsService();

		    var settings = settingsService.Load();

		    var themeService = new ThemeService();

		    // Apply application resources before window creation.
		    themeService.Apply(settings);

		    var viewModel = new MainWindowViewModel(
		        settingsService,
		        themeService,
		        settings);

		    var mainWindow = new MainWindow
		    {
		        DataContext = viewModel
		    };

		    // Connect ThemeService to the real native window.
		    themeService.AttachWindow(mainWindow, settings);

		    mainWindow.Opened += (_, _) =>
		    {
		        Console.WriteLine(
		            $"Actual window transparency: " +
		            $"{themeService.GetActualTransparencyLevel()}");
		    };

		    desktop.MainWindow = mainWindow;
		}

        base.OnFrameworkInitializationCompleted();
    }
}