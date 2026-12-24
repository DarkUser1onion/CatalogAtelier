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

    /// <summary>
    /// Gets the full path to the JSON file containing user settings.
    /// </summary>
    public string SettingsFilePath { get; }

    /// <summary>
    /// Initializes a settings service and determines the user configuration path.
    /// </summary>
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
    /// Loads settings from the JSON configuration file.
    /// Returns default settings when the file does not exist or contains invalid JSON.
    /// </summary>
    /// <returns>The loaded and normalized application settings.</returns>
    /// <exception cref="IOException">
    /// Thrown when the configuration file cannot be read.
    /// </exception>
    /// <exception cref="UnauthorizedAccessException">
    /// Thrown when access to the configuration file is denied.
    /// </exception>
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
    /// Normalizes and saves application settings using a temporary file
    /// before replacing the existing configuration.
    /// </summary>
    /// <param name="settings">Application settings to save.</param>
    /// <exception cref="ArgumentNullException">
    /// Thrown when the settings argument is null.
    /// </exception>
    /// <exception cref="IOException">
    /// Thrown when the configuration file cannot be written or replaced.
    /// </exception>
    /// <exception cref="UnauthorizedAccessException">
    /// Thrown when access to the configuration directory is denied.
    /// </exception>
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
    /// Restores the default application settings and saves them to the configuration file.
    /// </summary>
    /// <returns>The default application settings.</returns>
    /// <exception cref="IOException">
    /// Thrown when the default settings cannot be saved.
    /// </exception>
    /// <exception cref="UnauthorizedAccessException">
    /// Thrown when access to the configuration directory is denied.
    /// </exception>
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
