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