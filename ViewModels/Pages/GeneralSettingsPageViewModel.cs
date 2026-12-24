using QrCatalogGenerator.Services.Settings;

namespace QrCatalogGenerator.ViewModels.Pages;

public sealed class GeneralSettingsPageViewModel : ViewModelBase
{
    public string SettingsFilePath { get; }

    public string ApplicationVersion => "1.0.0";

    public string RuntimeVersion =>
        Environment.Version.ToString();

    public string Platform =>
        System.Runtime.InteropServices.RuntimeInformation
            .OSDescription;

    public GeneralSettingsPageViewModel(
        SettingsService settingsService)
    {
        SettingsFilePath = settingsService.SettingsFilePath;
    }
}