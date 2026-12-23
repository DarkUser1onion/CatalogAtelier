using QRCoder;
using QrCatalogGenerator.Models;

namespace QrCatalogGenerator.Services.Qr;

/// <summary>
/// Generates PNG QR codes for catalog products.
/// </summary>
public sealed class QrCodeService
{
    private const int DefaultPixelsPerModule = 8;

    /// <summary>
    /// Creates a text payload from product information.
    /// </summary>
    public string CreatePayload(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);

        if (string.IsNullOrWhiteSpace(product.Brand))
            throw new ArgumentException("Бренд не указан.");

        if (string.IsNullOrWhiteSpace(product.Name))
            throw new ArgumentException("Наименование не указано.");

        if (string.IsNullOrWhiteSpace(product.Gender))
            throw new ArgumentException("Пол не указан.");

        return string.Join("\n",
            $"№: {product.Number}",
            $"Бренд: {product.Brand.Trim()}",
            $"Наименование: {product.Name.Trim()}",
            $"Пол: {product.Gender.Trim()}");
    }

    /// <summary>
    /// Generates a PNG image containing a product QR code.
    /// </summary>
    /// <param name="product">Product information.</param>
    /// <param name="pixelsPerModule">Pixel size of each QR module.</param>
    /// <returns>PNG image as a byte array.</returns>
    public byte[] GeneratePng(
        Product product,
        int pixelsPerModule = DefaultPixelsPerModule)
    {
        if (pixelsPerModule is < 1 or > 30)
        {
            throw new ArgumentOutOfRangeException(
                nameof(pixelsPerModule),
                "Размер QR-кода должен быть от 1 до 30.");
        }

        var payload = CreatePayload(product);

        using var qrCodeData = QRCodeGenerator.GenerateQrCode(
            payload,
            QRCodeGenerator.ECCLevel.M,
            forceUtf8: true);

        using var qrCode = new PngByteQRCode(qrCodeData);

        return qrCode.GetGraphic(
            pixelsPerModule,
            drawQuietZones: true);
    }
}