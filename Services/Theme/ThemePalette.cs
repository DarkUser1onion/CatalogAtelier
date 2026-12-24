namespace QrCatalogGenerator.Services.Theme;

/// <summary>
/// Defines semantic colors used by an application theme.
/// </summary>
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