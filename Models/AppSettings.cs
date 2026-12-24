namespace QrCatalogGenerator.Models;

/// <summary>
/// Stores persistent application preferences, including appearance,
/// window behavior, interface layout, and QR generation settings.
/// </summary>
public sealed class AppSettings
{
    // Appearance

    /// <summary>
    /// Gets or sets the selected application theme.
    /// </summary>
    public string Theme { get; set; } = "Carbon";

    /// <summary>
    /// Gets or sets the selected interface accent color.
    /// </summary>
    public string AccentColor { get; set; } = "Plum";

    /// <summary>
    /// Gets or sets the interface density.
    /// </summary>
    public string UiDensity { get; set; } = "Comfortable";

    /// <summary>
    /// Gets or sets the interface scale factor.
    /// </summary>
    public double UiScale { get; set; } = 1.0;

    // Window appearance

    /// <summary>
    /// Gets or sets the window background effect mode.
    /// </summary>
    public string WindowEffect { get; set; } = "Acrylic";

    /// <summary>
    /// Gets or sets the window surface opacity.
    /// </summary>
    public double SurfaceOpacity { get; set; } = 0.85;

    /// <summary>
    /// Gets or sets a value indicating whether background blur is enabled.
    /// </summary>
    public bool EnableBlur { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether rounded corners are enabled.
    /// </summary>
    public bool RoundedCorners { get; set; } = true;

    // Motion

    /// <summary>
    /// Gets or sets a value indicating whether interface animations are enabled.
    /// </summary>
    public bool EnableAnimations { get; set; } = true;

    // Layout

    /// <summary>
    /// Gets or sets a value indicating whether the navigation sidebar is visible.
    /// </summary>
    public bool ShowSidebar { get; set; } = true;

    // QR generation defaults

    /// <summary>
    /// Gets or sets the default number of pixels per QR code module.
    /// </summary>
    public int QrPixelsPerModule { get; set; } = 8;

    /// <summary>
    /// Gets or sets the default QR error correction level.
    /// Supported values are L, M, Q, and H.
    /// </summary>
    public string QrErrorCorrection { get; set; } = "M";

    /// <summary>
    /// Gets or sets the default QR payload format.
    /// Supported values are Full and Compact.
    /// </summary>
    public string QrDataFormat { get; set; } = "Full";
}
