
using QrCatalogGenerator.Models;
using QrCatalogGenerator.Services.Settings;
using QrCatalogGenerator.Services.Theme;

namespace QrCatalogGenerator.ViewModels.Pages;

/// <summary>
/// Provides bindable properties for the application appearance settings page.
/// </summary>
public sealed class AppearancePageViewModel : ViewModelBase
{
    private readonly AppSettings _settings;
    private readonly SettingsService _settingsService;
    private readonly ThemeService _themeService;

    /// <summary>
    /// Gets the available application themes.
    /// </summary>
    public IReadOnlyList<string> ThemeOptions { get; } =
    [
        "Editorial",
        "Carbon",
        "Swiss",
        "Glass"
    ];

    /// <summary>
    /// Gets the available interface accent colors.
    /// </summary>
    public IReadOnlyList<string> AccentOptions { get; } =
    [
        "Olive",
        "Cobalt",
        "Terracotta",
        "Plum",
        "Amber"
    ];

    /// <summary>
    /// Gets the available interface density options.
    /// </summary>
    public IReadOnlyList<string> UiDensityOptions { get; } =
    [
        "Compact",
        "Comfortable",
        "Spacious"
    ];

    /// <summary>
    /// Gets the available native window effect modes.
    /// </summary>
    public IReadOnlyList<string> WindowEffectOptions { get; } =
    [
        "Opaque",
        "Acrylic",
        "Transparent"
    ];

    /// <summary>
    /// Gets a description of the currently selected theme.
    /// </summary>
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

    /// <summary>
    /// Gets whether the window opacity control is enabled.
    /// </summary>
    public bool IsOpacityEnabled =>
        _settings.WindowEffect != "Opaque";

    private string _saveStatus =
        "Изменения применяются автоматически.";

    /// <summary>
    /// Gets the latest status of applying and saving appearance settings.
    /// </summary>
    public string SaveStatus
    {
        get => _saveStatus;
        private set => SetProperty(ref _saveStatus, value);
    }

    /// <summary>
    /// Gets or sets the selected application theme. Changes are applied and saved automatically.
    /// </summary>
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

    /// <summary>
    /// Gets or sets the selected interface accent color. Changes are applied and saved automatically.
    /// </summary>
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

    /// <summary>
    /// Gets or sets the interface density. Changes are applied and saved automatically.
    /// </summary>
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

    /// <summary>
    /// Gets or sets the interface scale factor, clamped to the range 0.9 through 1.25.
    /// </summary>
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

    /// <summary>
    /// Gets or sets the window surface opacity, clamped to the range 0.65 through 1.0.
    /// </summary>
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

    /// <summary>
    /// Gets or sets the native window effect mode. Changes are applied and saved automatically.
    /// </summary>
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

    /// <summary>
    /// Gets or sets whether the window blur effect is enabled.
    /// </summary>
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

	/// <summary>
	/// Gets or sets whether rounded interface corners are enabled.
	/// </summary>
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

    /// <summary>
    /// Initializes a new instance of the appearance page view model.
    /// </summary>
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
