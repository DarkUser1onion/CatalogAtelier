using System.Text.Json;
using QrCatalogGenerator.Models;

namespace QrCatalogGenerator.Services.Settings;

/// <summary>
/// Loads and saves application settings in JSON format.
/// </summary>
public sealed class SettingsService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    private readonly string _settingsDirectory;

    public string SettingsFilePath { get; }

    public SettingsService()
    {
        var configRoot =
            Environment.GetEnvironmentVariable("XDG_CONFIG_HOME");

        if (string.IsNullOrWhiteSpace(configRoot))
        {
            configRoot = Environment.GetFolderPath(
                Environment.SpecialFolder.ApplicationData);
        }

        if (string.IsNullOrWhiteSpace(configRoot))
        {
            configRoot = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.UserProfile),
                ".config");
        }

        _settingsDirectory = Path.Combine(
            configRoot,
            "qr-catalog-generator");

        SettingsFilePath = Path.Combine(
            _settingsDirectory,
            "settings.json");
    }

    /// <summary>
    /// Loads settings or returns defaults.
    /// </summary>
    public AppSettings Load()
    {
        if (!File.Exists(SettingsFilePath))
            return new AppSettings();

        try
        {
            var json = File.ReadAllText(SettingsFilePath);

            var settings = JsonSerializer.Deserialize<AppSettings>(
                json,
                JsonOptions);

            return Normalize(settings ?? new AppSettings());
        }
        catch (JsonException)
        {
            // Invalid configuration: use safe defaults.
            return new AppSettings();
        }
    }

    /// <summary>
    /// Saves application settings atomically.
    /// </summary>
    public void Save(AppSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        Directory.CreateDirectory(_settingsDirectory);

        var normalized = Normalize(settings);

        var json = JsonSerializer.Serialize(
            normalized,
            JsonOptions);

        var temporaryPath = SettingsFilePath + ".tmp";

        try
        {
            File.WriteAllText(temporaryPath, json);

            File.Move(
                temporaryPath,
                SettingsFilePath,
                overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryPath))
                File.Delete(temporaryPath);
        }
    }

    /// <summary>
    /// Resets settings to default values.
    /// </summary>
    public AppSettings Reset()
    {
        var defaults = new AppSettings();

        Save(defaults);

        return defaults;
    }

    private static AppSettings Normalize(AppSettings settings)
    {
        return new AppSettings
        {
            Theme = NormalizeChoice(
                settings.Theme,
                "Carbon",
                "Editorial", "Carbon", "Swiss", "Glass"),

            AccentColor = NormalizeChoice(
                settings.AccentColor,
                "Plum",
                "Olive", "Cobalt", "Terracotta", "Plum", "Amber"),

            UiDensity = NormalizeChoice(
                settings.UiDensity,
                "Comfortable",
                "Compact", "Comfortable", "Spacious"),

            UiScale = Math.Clamp(settings.UiScale, 0.9, 1.25),

            WindowEffect = NormalizeChoice(
                settings.WindowEffect,
                "Acrylic",
                "Opaque", "Acrylic", "Transparent"),

            SurfaceOpacity = Math.Clamp(
                settings.SurfaceOpacity, 0.65, 1.0),

            EnableBlur = settings.EnableBlur,

            RoundedCorners = settings.RoundedCorners,

            EnableAnimations = settings.EnableAnimations,

            ShowSidebar = settings.ShowSidebar,

            QrPixelsPerModule = Math.Clamp(
                settings.QrPixelsPerModule, 1, 30),

            QrErrorCorrection = NormalizeChoice(
                settings.QrErrorCorrection,
                "M",
                "L", "M", "Q", "H"),

            QrDataFormat = NormalizeChoice(
                settings.QrDataFormat,
                "Full",
                "Full", "Compact")
        };
    }

    private static string NormalizeChoice(
        string? value,
        string fallback,
        params string[] allowed)
    {
        if (string.IsNullOrWhiteSpace(value))
            return fallback;

        return allowed.FirstOrDefault(
            option => string.Equals(
                option,
                value,
                StringComparison.OrdinalIgnoreCase))
            ?? fallback;
    }
}
