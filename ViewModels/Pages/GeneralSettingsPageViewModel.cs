using System.Reflection;
using System.Runtime.InteropServices;
using QrCatalogGenerator.Services.Settings;

namespace QrCatalogGenerator.ViewModels.Pages;

/// <summary>
/// Provides application and environment information for the general settings page.
/// </summary>
public sealed class GeneralSettingsPageViewModel : ViewModelBase
{
    private static Assembly ApplicationAssembly =>
        Assembly.GetEntryAssembly()
        ?? typeof(GeneralSettingsPageViewModel).Assembly;

    /// <summary>
    /// Gets the full path to the local application settings file.
    /// </summary>
    public string SettingsFilePath { get; }

    /// <summary>
    /// Gets the application product name from assembly metadata.
    /// </summary>
    public string ApplicationName =>
        ApplicationAssembly
            .GetCustomAttribute<AssemblyProductAttribute>()
            ?.Product ?? "Catalog Atelier";

    /// <summary>
    /// Gets the informational application version from assembly metadata.
    /// </summary>
    public string ApplicationVersion =>
        ApplicationAssembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
            ?.InformationalVersion
        ?? ApplicationAssembly.GetName().Version?.ToString(3)
        ?? "Unknown";

    /// <summary>
    /// Gets the developer or company name from assembly metadata.
    /// </summary>
    public string Developer =>
        ApplicationAssembly
            .GetCustomAttribute<AssemblyCompanyAttribute>()
            ?.Company ?? "Не указан";

    /// <summary>
    /// Gets the version of the .NET runtime executing the application.
    /// </summary>
    public string RuntimeVersion =>
        $".NET {Environment.Version}";

    /// <summary>
    /// Gets the current operating system name or platform description.
    /// </summary>
    public string Platform =>
        OperatingSystem.IsWindows() ? "Windows" :
        OperatingSystem.IsMacOS() ? "macOS" :
        OperatingSystem.IsLinux() ? "Linux" :
        RuntimeInformation.OSDescription;

    /// <summary>
    /// Gets the URL of the application's source code repository.
    /// </summary>
    public string RepositoryUrl =>
        "https://github.com/DarkUser1onion/CatalogAtelier";

    /// <summary>
    /// Initializes a new instance of the general settings page view model.
    /// </summary>
    public GeneralSettingsPageViewModel(
        SettingsService settingsService)
    {
        SettingsFilePath = settingsService.SettingsFilePath;
    }
}
