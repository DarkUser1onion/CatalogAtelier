
using QRCoder;
using QrCatalogGenerator.Models;

namespace QrCatalogGenerator.Services.Qr;

/// <summary>
/// Generates PNG QR codes for catalog products.
/// </summary>
public sealed class QrCodeService
{
    private const int DefaultPixelsPerModule = 8;
    private const string DefaultErrorCorrection = "M";

    /// <summary>
    /// Creates a textual QR payload from the specified product.
    /// </summary>
    /// <param name="product">Product whose information will be encoded.</param>
    /// <param name="dataFormat">Payload format: Full or Compact.</param>
    /// <returns>Formatted product information to encode into a QR code.</returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when the product is null.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Thrown when required product fields are empty or the format is unsupported.
    /// </exception>
    public string CreatePayload(
        Product product,
        string dataFormat = "Full")
    {
        ArgumentNullException.ThrowIfNull(product);

        if (string.IsNullOrWhiteSpace(product.Brand))
            throw new ArgumentException("Бренд не указан.");

        if (string.IsNullOrWhiteSpace(product.Name))
            throw new ArgumentException("Наименование не указано.");

        if (string.IsNullOrWhiteSpace(product.Gender))
            throw new ArgumentException("Пол не указан.");

        var number = product.Number.ToString();
        var brand = product.Brand.Trim();
        var name = product.Name.Trim();
        var gender = product.Gender.Trim();

        return dataFormat?.Trim().ToUpperInvariant() switch
        {
            "FULL" => string.Join("\n",
                $"№: {number}",
                $"Бренд: {brand}",
                $"Наименование: {name}",
                $"Пол: {gender}"),

            "COMPACT" => string.Join(" | ",
                number,
                brand,
                name,
                gender),

            _ => throw new ArgumentException(
                "Формат данных должен быть Full или Compact.",
                nameof(dataFormat))
        };
    }


    /// <summary>
    /// Generates a PNG image containing the product QR code.
    /// </summary>
    /// <param name="product">Product whose information will be encoded.</param>
    /// <param name="pixelsPerModule">Number of pixels per QR code module, from 1 to 30.</param>
    /// <param name="errorCorrection">QR error correction level: L, M, Q, or H.</param>
    /// <param name="dataFormat">Payload format: Full or Compact.</param>
    /// <returns>PNG image data as a byte array.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the module size is outside the supported range.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Thrown when the error correction level or payload format is unsupported,
    /// or required product data is missing.
    /// </exception>
    public byte[] GeneratePng(
        Product product,
        int pixelsPerModule = DefaultPixelsPerModule,
        string errorCorrection = DefaultErrorCorrection,
        string dataFormat = "Full")
    {
        if (pixelsPerModule is < 1 or > 30)
        {
            throw new ArgumentOutOfRangeException(
                nameof(pixelsPerModule),
                "Размер QR-кода должен быть от 1 до 30.");
        }

        var eccLevel = errorCorrection?.Trim().ToUpperInvariant() switch
        {
            "L" => QRCodeGenerator.ECCLevel.L,
            "M" => QRCodeGenerator.ECCLevel.M,
            "Q" => QRCodeGenerator.ECCLevel.Q,
            "H" => QRCodeGenerator.ECCLevel.H,
            _ => throw new ArgumentException(
                "Уровень коррекции должен быть L, M, Q или H.",
                nameof(errorCorrection))
        };

        var payload = CreatePayload(product, dataFormat);

        using var qrCodeData = QRCodeGenerator.GenerateQrCode(
            payload,
            eccLevel,
            forceUtf8: true);

        using var qrCode = new PngByteQRCode(qrCodeData);

        return qrCode.GetGraphic(
            pixelsPerModule,
            drawQuietZones: true);
    }
}
