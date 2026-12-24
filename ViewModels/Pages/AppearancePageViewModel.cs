
using QrCatalogGenerator.Models;
using QrCatalogGenerator.Services.Settings;
using QrCatalogGenerator.Services.Theme;

namespace QrCatalogGenerator.ViewModels.Pages;

public sealed class AppearancePageViewModel : ViewModelBase
{
    private readonly AppSettings _settings;
    private readonly SettingsService _settingsService;
    private readonly ThemeService _themeService;

    public IReadOnlyList<string> ThemeOptions { get; } =
    [
        "Editorial",
        "Carbon",
        "Swiss",
        "Glass"
    ];

    public IReadOnlyList<string> AccentOptions { get; } =
    [
        "Olive",
        "Cobalt",
        "Terracotta",
        "Plum",
        "Amber"
    ];

    public IReadOnlyList<string> UiDensityOptions { get; } =
    [
        "Compact",
        "Comfortable",
        "Spacious"
    ];

    public IReadOnlyList<string> WindowEffectOptions { get; } =
    [
        "Opaque",
        "Acrylic",
        "Transparent"
    ];

    public string ThemeDescription =>
        SelectedTheme switch
        {
            "Editorial" =>
                "Тёплая бумага, графитовая типографика и спокойные природные оттенки.",
            "Carbon" =>
                "Глубокие тёмные поверхности и сдержанная контрастность.",
            "Swiss" =>
                "Строгая сетка, чистые поверхности и геометрическая композиция.",
            "Glass" =>
                "Многослойные поверхности и холодная цветовая палитра.",
            _ => string.Empty
        };

    public bool IsOpacityEnabled =>
        _settings.WindowEffect != "Opaque";

    private string _saveStatus =
        "Изменения применяются автоматически.";

    public string SaveStatus
    {
        get => _saveStatus;
        private set => SetProperty(ref _saveStatus, value);
    }

    public string SelectedTheme
    {
        get => _settings.Theme;
        set
        {
            if (_settings.Theme == value)
                return;

            _settings.Theme = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(ThemeDescription));

            ApplyAndSave();
        }
    }

    public string SelectedAccentColor
    {
        get => _settings.AccentColor;
        set
        {
            if (_settings.AccentColor == value)
                return;

            _settings.AccentColor = value;
            OnPropertyChanged();

            ApplyAndSave();
        }
    }

    public string SelectedUiDensity
    {
        get => _settings.UiDensity;
        set
        {
            if (_settings.UiDensity == value)
                return;

            _settings.UiDensity = value;
            OnPropertyChanged();

            ApplyAndSave();
        }
    }

    public double UiScale
    {
        get => _settings.UiScale;
        set
        {
            var normalized = Math.Clamp(value, 0.9, 1.25);

            if (Math.Abs(_settings.UiScale - normalized) < 0.005)
                return;

            _settings.UiScale = normalized;
            OnPropertyChanged();

            ApplyAndSave();
        }
    }

    public double SurfaceOpacity
    {
        get => _settings.SurfaceOpacity;
        set
        {
            var normalized = Math.Clamp(value, 0.65, 1.0);

            if (Math.Abs(_settings.SurfaceOpacity - normalized) < 0.005)
                return;

            _settings.SurfaceOpacity = normalized;
            OnPropertyChanged();

            ApplyAndSave();
        }
    }

    public string SelectedWindowEffect
    {
        get => _settings.WindowEffect;
        set
        {
            if (_settings.WindowEffect == value)
                return;

            _settings.WindowEffect = value;

            OnPropertyChanged();
            OnPropertyChanged(nameof(IsOpacityEnabled));

            ApplyAndSave();
        }
    }

    public bool EnableBlur
    {
        get => _settings.EnableBlur;
        set
        {
            if (_settings.EnableBlur == value)
                return;

            _settings.EnableBlur = value;
            OnPropertyChanged();

            ApplyAndSave();
        }
    }

	public bool RoundedCorners
	{
	    get => _settings.RoundedCorners;
	    set
	    {
	        if (_settings.RoundedCorners == value)
	            return;

	        _settings.RoundedCorners = value;
	        OnPropertyChanged();

	        ApplyAndSave();
	    }
	}

    public AppearancePageViewModel(
        AppSettings settings,
        SettingsService settingsService,
        ThemeService themeService)
    {
        _settings = settings;
        _settingsService = settingsService;
        _themeService = themeService;
    }

    private void ApplyAndSave()
    {
        try
        {
            _themeService.Apply(_settings);
            _settingsService.Save(_settings);

            SaveStatus = "Настройки применены и сохранены.";
        }
        catch (Exception exception)
        {
            SaveStatus =
                $"Ошибка сохранения настроек: {exception.Message}";
        }
    }
}
