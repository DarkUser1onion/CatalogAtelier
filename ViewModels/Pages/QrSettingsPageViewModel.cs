using QrCatalogGenerator.Models;
using QrCatalogGenerator.Services.Settings;

namespace QrCatalogGenerator.ViewModels.Pages;

public sealed class QrSettingsPageViewModel : ViewModelBase
{
    private readonly AppSettings _settings;
    private readonly SettingsService _settingsService;
    private readonly Action<int> _onQrSizeChanged;

    public IReadOnlyList<int> PixelOptions { get; } =
    [
        4, 6, 8, 10, 12, 16, 20
    ];

    public string SizeDescription =>
        $"Текущий размер: {PixelsPerModule} пикселей на модуль.";

    public int PixelsPerModule
    {
        get => _settings.QrPixelsPerModule;
        set
        {
            if (_settings.QrPixelsPerModule == value)
                return;

            _settings.QrPixelsPerModule = value;

            OnPropertyChanged();
            OnPropertyChanged(nameof(SizeDescription));

            _settingsService.Save(_settings);
            _onQrSizeChanged(value);
        }
    }

    public string ErrorCorrection =>
        _settings.QrErrorCorrection;

    public QrSettingsPageViewModel(
        AppSettings settings,
        SettingsService settingsService,
        Action<int> onQrSizeChanged)
    {
        _settings = settings;
        _settingsService = settingsService;
        _onQrSizeChanged = onQrSizeChanged;
    }
}