using Avalonia;
using Avalonia.Media;
using Avalonia.Controls;
using Avalonia.Styling;
using QrCatalogGenerator.Models;

namespace QrCatalogGenerator.Services.Theme;

/// <summary>
/// Applies application themes and accent colors at runtime.
/// </summary>
public sealed class ThemeService
{
    private static readonly Dictionary<string, ThemePalette> Palettes =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["Editorial"] = new ThemePalette(
                "#F1EEE6",
                "#FAF8F2",
                "#E9E4D9",
                "#FFFFFF",
                "#25251F",
                "#77766D",
                "#D8D2C6",
                "#ECE7DC",
                "#E3E9DC",
                "#FFFFFF",
                "#E3E9DC"),

            ["Carbon"] = new ThemePalette(
                "#141519",
                "#1C1E23",
                "#252830",
                "#2B2F38",
                "#F0EFEA",
                "#A1A4AC",
                "#383C45",
                "#252830",
                "#343B4B",
                "#FFFFFF",
                "#3A3442"),

            ["Swiss"] = new ThemePalette(
                "#F4F4F1",
                "#FFFFFF",
                "#ECEDEA",
                "#FFFFFF",
                "#181A20",
                "#747982",
                "#D8DBDF",
                "#E9EAEC",
                "#E2E9F7",
                "#FFFFFF",
                "#E2E9F7"),

            ["Glass"] = new ThemePalette(
                "#111925",
                "#202B3B",
                "#28364A",
                "#33435A",
                "#F1F5F9",
                "#A7B3C5",
                "#42516A",
                "#27364A",
                "#3C4B66",
                "#FFFFFF",
                "#35445D")
        };

    private static readonly Dictionary<string, string> Accents =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["Olive"] = "#75885F",
            ["Cobalt"] = "#5275C7",
            ["Terracotta"] = "#BD7357",
            ["Plum"] = "#9275A7",
            ["Amber"] = "#BE9654"
        };

    /// <summary>
    /// Applies a theme and accent color to the current application.
    /// </summary>
    public void Apply(AppSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var app = Application.Current
            ?? throw new InvalidOperationException(
                "Avalonia application is not initialized.");

        var themeName = Palettes.ContainsKey(settings.Theme)
            ? settings.Theme
            : "Carbon";

        var palette = Palettes[themeName];

        var accentName = Accents.ContainsKey(settings.AccentColor)
            ? settings.AccentColor
            : "Plum";

        var accent = Accents[accentName];

        var isLight = themeName is "Editorial" or "Swiss";

        var opacity = Math.Clamp(
            settings.SurfaceOpacity,
            0.65,
            1.0);

        var resources = app.Resources;

        // Main backgrounds.
        SetBrush(resources, "AppBackgroundBrush",
            palette.WindowBackground);

        SetBrush(resources, "SurfaceBrush",
            palette.Surface, opacity);

        SetBrush(resources, "SurfaceAltBrush",
            palette.SurfaceAlt, opacity);

        SetBrush(resources, "SurfaceElevatedBrush",
            palette.SurfaceElevated, opacity);

        // Text.
        SetBrush(resources, "TextPrimaryBrush",
            palette.TextPrimary);

        SetBrush(resources, "TextSecondaryBrush",
            palette.TextSecondary);

        // Borders and controls.
        SetBrush(resources, "BorderBrush",
            palette.Border);

        SetBrush(resources, "TableHeaderBrush",
            palette.TableHeader, opacity);

        SetBrush(resources, "SelectionBrush",
            palette.Selection, opacity);

        // Accent.
        SetBrush(resources, "AccentBrush", accent);

        SetBrush(resources, "AccentHoverBrush",
            Lighten(accent, 0.12));

        SetBrush(resources, "AccentPressedBrush",
            Lighten(accent, -0.10));

        SetBrush(resources, "AccentSoftBrush",
            isLight ? palette.AccentSoft : accent, 0.35);

        // Special surfaces.
        SetBrush(resources, "PreviewBackgroundBrush",
            palette.PreviewBackground);

        // Semantic colors.
        SetBrush(resources, "SuccessBrush", "#4F9B78");
        SetBrush(resources, "WarningBrush", "#C79A4B");
        SetBrush(resources, "DangerBrush", "#C65F62");

        // System control theme.
        app.RequestedThemeVariant =
            isLight ? ThemeVariant.Light : ThemeVariant.Dark;
    }

    private static void SetBrush(
        IResourceDictionary resources,
        string key,
        string color,
        double opacity = 1.0)
    {
        var parsed = Color.Parse(color);

        var alpha = (byte)Math.Clamp(
            Math.Round(parsed.A * opacity),
            0,
            255);

        resources[key] = new SolidColorBrush(
            Color.FromArgb(
                alpha,
                parsed.R,
                parsed.G,
                parsed.B));
    }

    private static string Lighten(string hex, double amount)
    {
        var color = Color.Parse(hex);

        byte Adjust(byte channel)
        {
            var value = amount >= 0
                ? channel + (255 - channel) * amount
                : channel * (1 + amount);

            return (byte)Math.Clamp(
                Math.Round(value),
                0,
                255);
        }

        return Color.FromArgb(
            color.A,
            Adjust(color.R),
            Adjust(color.G),
            Adjust(color.B)).ToString();
    }
}