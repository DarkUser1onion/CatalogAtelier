using System.Reflection;
using System.Runtime.InteropServices;
using QrCatalogGenerator.Services.Settings;

namespace QrCatalogGenerator.ViewModels.Pages;

public sealed class GeneralSettingsPageViewModel : ViewModelBase
{
    private static Assembly ApplicationAssembly =>
        Assembly.GetEntryAssembly()
        ?? typeof(GeneralSettingsPageViewModel).Assembly;

    public string SettingsFilePath { get; }

    public string ApplicationName =>
        ApplicationAssembly
            .GetCustomAttribute<AssemblyProductAttribute>()
            ?.Product ?? "Catalog Atelier";

    public string ApplicationVersion =>
        ApplicationAssembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
            ?.InformationalVersion
        ?? ApplicationAssembly.GetName().Version?.ToString(3)
        ?? "Unknown";

    public string Developer =>
        ApplicationAssembly
            .GetCustomAttribute<AssemblyCompanyAttribute>()
            ?.Company ?? "Не указан";

    public string RuntimeVersion =>
        $".NET {Environment.Version}";

    public string Platform =>
        OperatingSystem.IsWindows() ? "Windows" :
        OperatingSystem.IsMacOS() ? "macOS" :
        OperatingSystem.IsLinux() ? "Linux" :
        RuntimeInformation.OSDescription;

    public string RepositoryUrl =>
        "https://github.com/DarkUser1onion/CatalogAtelier";

    public GeneralSettingsPageViewModel(
        SettingsService settingsService)
    {
        SettingsFilePath = settingsService.SettingsFilePath;
    }
}
