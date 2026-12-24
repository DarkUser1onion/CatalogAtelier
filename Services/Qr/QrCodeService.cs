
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

    public byte[] GeneratePng(
        Product product,
        int pixelsPerModule = DefaultPixelsPerModule,
        string errorCorrection = DefaultErrorCorrection)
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

        var payload = CreatePayload(product);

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
