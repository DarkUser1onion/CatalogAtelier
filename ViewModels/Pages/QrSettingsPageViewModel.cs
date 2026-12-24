
using QrCatalogGenerator.Models;
using QrCatalogGenerator.Services.Settings;

namespace QrCatalogGenerator.ViewModels.Pages;

public sealed class QrSettingsPageViewModel : ViewModelBase
{
    private readonly AppSettings _settings;
    private readonly SettingsService _settingsService;
    private readonly Action<int> _onQrSizeChanged;
    private readonly Action _onQrSettingsChanged;

    public IReadOnlyList<int> PixelOptions { get; } =
    [
        4, 6, 8, 10, 12, 16, 20
    ];

    public IReadOnlyList<string> ErrorCorrectionOptions { get; } =
    [
        "L", "M", "Q", "H"
    ];

    public IReadOnlyList<string> DataFormatOptions { get; } =
    [
        "Full",
        "Compact"
    ];

    public string SizeDescription =>
        $"Текущий размер: {PixelsPerModule} пикселей на модуль.";

    public string ErrorCorrectionDescription =>
        ErrorCorrection switch
        {
            "L" => "Низкая коррекция. Восстанавливает около 7% данных.",
            "M" => "Средняя коррекция. Восстанавливает около 15% данных.",
            "Q" => "Высокая коррекция. Восстанавливает около 25% данных.",
            "H" => "Максимальная коррекция. Восстанавливает около 30% данных.",
            _ => "Выберите уровень коррекции."
        };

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

     public string DataFormatDescription =>
         DataFormat switch
         {
             "Full" => "Полная карточка: каждое поле отображается с новой строки.",
             "Compact" => "Компактная карточка: все поля объединены в одну строку.",
             _ => "Выберите формат данных."
         };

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
