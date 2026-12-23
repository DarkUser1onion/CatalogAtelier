namespace QrCatalogGenerator.Models;

/// <summary>
/// Represents a product imported from an Excel catalog.
/// </summary>
public sealed record Product
{
    /// <summary>
    /// Product number from the source catalog.
    /// </summary>
    public int Number { get; init; }

    /// <summary>
    /// Product brand.
    /// </summary>
    public string Brand { get; init; } = string.Empty;

    /// <summary>
    /// Product name.
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Original gender code from the source catalog.
    /// </summary>
    public string Gender { get; init; } = string.Empty;
}