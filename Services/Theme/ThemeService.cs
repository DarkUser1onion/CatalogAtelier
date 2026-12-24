using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;

using QrCatalogGenerator.Models;

namespace QrCatalogGenerator.Services.Theme;

/// <summary>
/// Applies application themes, accent colors and native window transparency.
/// </summary>
public sealed class ThemeService
{
    private Window? _window;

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
    /// Attaches the native application window and applies the supplied settings.
    /// </summary>
    /// <param name="window">Window whose appearance will be managed.</param>
    /// <param name="settings">Settings used to initialize the appearance.</param>
    /// <exception cref="ArgumentNullException">
    /// Thrown when the window or settings argument is null.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the Avalonia application has not been initialized.
    /// </exception>
    public void AttachWindow(Window window, AppSettings settings)
    {
        _window = window
            ?? throw new ArgumentNullException(nameof(window));

        Apply(settings);
    }

    /// <summary>
    /// Applies the selected theme, accent color, interface dimensions,
    /// and window transparency configuration.
    /// </summary>
    /// <param name="settings">Application settings that determine the appearance.</param>
    /// <exception cref="ArgumentNullException">
    /// Thrown when the settings argument is null.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the Avalonia application has not been initialized.
    /// </exception>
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

        var isOpaque = settings.WindowEffect == "Opaque";

        // This opacity controls the BASE BACKGROUND OF THE WHOLE WINDOW.
        var windowOpacity = isOpaque
            ? 1.0
            : Math.Clamp(settings.SurfaceOpacity, 0.65, 1.0);

        var resources = app.Resources;
        ApplyScale(resources, settings.UiScale);

		ApplyDensity(resources, settings.UiDensity);
		ApplyRadii(resources, settings.RoundedCorners);
        // Entire application window background.
        SetBrush(
            resources,
            "AppBackgroundBrush",
            palette.WindowBackground,
            windowOpacity);

        // Internal panels remain readable and independent
        // from the window opacity slider.
        SetBrush(resources, "SurfaceBrush", palette.Surface);
        SetBrush(resources, "SurfaceAltBrush", palette.SurfaceAlt);
        SetBrush(resources, "SurfaceElevatedBrush", palette.SurfaceElevated);

        // Typography.
        SetBrush(resources, "TextPrimaryBrush", palette.TextPrimary);
        SetBrush(resources, "TextSecondaryBrush", palette.TextSecondary);

        // Borders and selection.
        SetBrush(resources, "BorderBrush", palette.Border);
        SetBrush(resources, "TableHeaderBrush", palette.TableHeader);
        SetBrush(resources, "SelectionBrush", palette.Selection);

        // Accent.
        SetBrush(resources, "AccentBrush", accent);
        SetBrush(resources, "AccentHoverBrush", Lighten(accent, 0.12));
        SetBrush(resources, "AccentPressedBrush", Lighten(accent, -0.10));
        SetBrush(resources, "AccentSoftBrush", palette.AccentSoft);

        // Other surfaces.
        SetBrush(
            resources,
            "PreviewBackgroundBrush",
            palette.PreviewBackground);

        SetBrush(resources, "SuccessBrush", "#4F9B78");
        SetBrush(resources, "WarningBrush", "#C79A4B");
        SetBrush(resources, "DangerBrush", "#C65F62");

        app.RequestedThemeVariant =
            isLight ? ThemeVariant.Light : ThemeVariant.Dark;

        // Update the actual native window when available.
        if (_window is not null)
        {
            ApplyWindowTransparency(settings, palette);
        }
    }

    /// <summary>
    /// Reports the transparency level currently provided by the native window.
    /// </summary>
    /// <returns>
    /// The actual transparency level, or a message indicating that no window is attached.
    /// </returns>
    public string GetActualTransparencyLevel()
    {
        return _window?.ActualTransparencyLevel.ToString()
            ?? "Window not attached";
    }

    private void ApplyWindowTransparency(
        AppSettings settings,
        ThemePalette palette)
    {
        if (_window is null)
            return;

        // The native window itself must be transparent.
        _window.Background = Brushes.Transparent;

        // Fallback when the compositor does not support transparency.
        _window.TransparencyBackgroundFallback =
            new SolidColorBrush(Color.Parse(palette.WindowBackground));

        _window.TransparencyLevelHint = settings.WindowEffect switch
        {
            "Opaque" =>
            [
                WindowTransparencyLevel.None
            ],

            "Acrylic" when settings.EnableBlur =>
            [
                WindowTransparencyLevel.AcrylicBlur,
                WindowTransparencyLevel.Blur,
                WindowTransparencyLevel.Transparent
            ],

            "Acrylic" =>
            [
                WindowTransparencyLevel.Transparent
            ],

            "Transparent" =>
            [
                WindowTransparencyLevel.Transparent
            ],

            _ =>
            [
                WindowTransparencyLevel.Transparent
            ]
        };
    }

	private static void ApplyScale(
	    IResourceDictionary resources,
	    double scale)
	{
	    scale = Math.Clamp(scale, 0.9, 1.25);

	    resources["PageTitleSize"] = 28.0 * scale;
	    resources["SectionTitleSize"] = 19.0 * scale;
	    resources["BodyTextSize"] = 13.0 * scale;
	    resources["CaptionTextSize"] = 11.0 * scale;

	    resources["SpaceXS"] = 4.0 * scale;
	    resources["SpaceS"] = 8.0 * scale;
	    resources["SpaceM"] = 12.0 * scale;
	    resources["SpaceL"] = 20.0 * scale;
	    resources["SpaceXL"] = 28.0 * scale;
	}

	private static void ApplyDensity(
	    IResourceDictionary resources,
	    string density)
	{
	    var dimensions = density switch
	    {
	        "Compact" => (
	            Button: new Thickness(10, 6),
	            TextBox: new Thickness(7, 5),
	            ComboBox: new Thickness(6, 4)
	        ),

	        "Spacious" => (
	            Button: new Thickness(18, 13),
	            TextBox: new Thickness(13, 10),
	            ComboBox: new Thickness(11, 9)
	        ),

	        _ => (
	            Button: new Thickness(14, 10),
	            TextBox: new Thickness(10, 8),
	            ComboBox: new Thickness(8, 6)
	        )
	    };

	    resources["ButtonPadding"] = dimensions.Button;
	    resources["TextBoxPadding"] = dimensions.TextBox;
	    resources["ComboBoxPadding"] = dimensions.ComboBox;
	}

	private static void ApplyRadii(
	    IResourceDictionary resources,
	    bool rounded)
	{
	    resources["RadiusSmall"] = new CornerRadius(
	        rounded ? 5 : 0);

	    resources["RadiusMedium"] = new CornerRadius(
	        rounded ? 9 : 0);

	    resources["RadiusLarge"] = new CornerRadius(
	        rounded ? 14 : 0);

	    resources["ButtonCornerRadius"] = new CornerRadius(
	        rounded ? 8 : 0);

	    resources["InputCornerRadius"] = new CornerRadius(
	        rounded ? 7 : 0);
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
