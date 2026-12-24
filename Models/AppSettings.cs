namespace QrCatalogGenerator.Models;

/// <summary>
/// Stores persistent application preferences.
/// </summary>
public sealed class AppSettings
{
    // Appearance
    public string Theme { get; set; } = "Carbon";

    public string AccentColor { get; set; } = "Plum";

    public string UiDensity { get; set; } = "Comfortable";

    public double UiScale { get; set; } = 1.0;

    // Window appearance
    public string WindowEffect { get; set; } = "Acrylic";

    public double SurfaceOpacity { get; set; } = 0.85;

    public bool EnableBlur { get; set; } = true;

    public bool RoundedCorners { get; set; } = true;

    // Motion
    public bool EnableAnimations { get; set; } = true;

    // Layout
    public bool ShowSidebar { get; set; } = true;

    // QR generation defaults
    public int QrPixelsPerModule { get; set; } = 8;

    public string QrErrorCorrection { get; set; } = "M";

    public string QrDataFormat { get; set; } = "Full";
}
