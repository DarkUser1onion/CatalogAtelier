namespace QrCatalogGenerator.Models;

/// <summary>
/// Represents a product imported from an Excel catalog.
/// Contains the product information used to create its QR code.
/// </summary>
public sealed record Product
{
    /// <summary>
    /// Gets the product number from the source catalog.
    /// </summary>
    public int Number { get; init; }

    /// <summary>
    /// Gets the product brand.
    /// </summary>
    public string Brand { get; init; } = string.Empty;

    /// <summary>
    /// Gets the product name.
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Gets the original gender code from the source catalog.
    /// </summary>
    public string Gender { get; init; } = string.Empty;
}
