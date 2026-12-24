namespace QrCatalogGenerator.Services.Theme;

/// <summary>
/// Defines the semantic colors used by an application theme.
/// Each property represents a color resource used by the interface.
/// </summary>
/// <param name="WindowBackground">Background color of the application window.</param>
/// <param name="Surface">Primary color of interface panels.</param>
/// <param name="SurfaceAlt">Alternative surface color for secondary elements.</param>
/// <param name="SurfaceElevated">Background color for elevated interface surfaces.</param>
/// <param name="TextPrimary">Primary text color.</param>
/// <param name="TextSecondary">Secondary text and caption color.</param>
/// <param name="Border">Color used for borders and separators.</param>
/// <param name="TableHeader">Background color of table headers.</param>
/// <param name="Selection">Background color used for selected elements.</param>
/// <param name="PreviewBackground">Background color of the QR preview area.</param>
/// <param name="AccentSoft">Soft variant of the theme accent color.</param>
public sealed record ThemePalette(
    string WindowBackground,
    string Surface,
    string SurfaceAlt,
    string SurfaceElevated,
    string TextPrimary,
    string TextSecondary,
    string Border,
    string TableHeader,
    string Selection,
    string PreviewBackground,
    string AccentSoft);