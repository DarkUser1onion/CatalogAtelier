
using QrCatalogGenerator.Models;
using QrCatalogGenerator.Services.Settings;

namespace QrCatalogGenerator.ViewModels.Pages;

/// <summary>
/// Provides bindable properties for configuring QR code generation.
/// </summary>
public sealed class QrSettingsPageViewModel : ViewModelBase
{
    private readonly AppSettings _settings;
    private readonly SettingsService _settingsService;
    private readonly Action<int> _onQrSizeChanged;
    private readonly Action _onQrSettingsChanged;

    /// <summary>
    /// Gets the available QR code pixel-per-module values.
    /// </summary>
    public IReadOnlyList<int> PixelOptions { get; } =
    [
        4, 6, 8, 10, 12, 16, 20
    ];

    /// <summary>
    /// Gets the available QR error correction levels.
    /// </summary>
    public IReadOnlyList<string> ErrorCorrectionOptions { get; } =
    [
        "L", "M", "Q", "H"
    ];

    /// <summary>
    /// Gets the available QR payload formats.
    /// </summary>
    public IReadOnlyList<string> DataFormatOptions { get; } =
    [
        "Full",
        "Compact"
    ];

    /// <summary>
    /// Gets a description of the selected QR module size.
    /// </summary>
    public string SizeDescription =>
        $"Текущий размер: {PixelsPerModule} пикселей на модуль.";

    /// <summary>
    /// Gets a description of the selected error correction level.
    /// </summary>
    public string ErrorCorrectionDescription =>
        ErrorCorrection switch
        {
            "L" => "Низкая коррекция. Восстанавливает около 7% данных.",
            "M" => "Средняя коррекция. Восстанавливает около 15% данных.",
            "Q" => "Высокая коррекция. Восстанавливает около 25% данных.",
            "H" => "Максимальная коррекция. Восстанавливает около 30% данных.",
            _ => "Выберите уровень коррекции."
        };

     /// <summary>
     /// Gets or sets the QR payload format.
     /// </summary>
     public string DataFormat
     {
         get => _settings.QrDataFormat;
         set
         {
             if (_settings.QrDataFormat == value)
                 return;

             _settings.QrDataFormat = value;

             OnPropertyChanged();
             OnPropertyChanged(nameof(DataFormatDescription));

             _settingsService.Save(_settings);
             _onQrSettingsChanged();
         }
     }

     /// <summary>
     /// Gets a description of the selected QR payload format.
     /// </summary>
     public string DataFormatDescription =>
         DataFormat switch
         {
             "Full" => "Полная карточка: каждое поле отображается с новой строки.",
             "Compact" => "Компактная карточка: все поля объединены в одну строку.",
             _ => "Выберите формат данных."
         };

    /// <summary>
    /// Gets or sets the number of pixels per QR code module.
    /// </summary>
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

    /// <summary>
    /// Gets or sets the QR error correction level.
    /// </summary>
    public string ErrorCorrection
    {
        get => _settings.QrErrorCorrection;
        set
        {
            if (_settings.QrErrorCorrection == value)
                return;

            _settings.QrErrorCorrection = value;

            OnPropertyChanged();
            OnPropertyChanged(nameof(ErrorCorrectionDescription));

            _settingsService.Save(_settings);
            _onQrSettingsChanged();
        }
    }

    /// <summary>
    /// Initializes a new instance of the QR settings page view model.
    /// </summary>
    public QrSettingsPageViewModel(
        AppSettings settings,
        SettingsService settingsService,
        Action<int> onQrSizeChanged,
        Action onQrSettingsChanged)
    {
        _settings = settings;
        _settingsService = settingsService;
        _onQrSizeChanged = onQrSizeChanged;
        _onQrSettingsChanged = onQrSettingsChanged;
    }
}
