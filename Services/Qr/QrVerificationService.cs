using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using ZXing.ImageSharp;

namespace QrCatalogGenerator.Services.Qr;

/// <summary>
/// Provides functionality for reading QR code images and checking
/// their decoded content against expected payload data.
/// </summary>
public sealed class QrVerificationService
{
    /// <summary>
    /// Contains the result of a QR code readability and payload comparison check.
    /// </summary>
    /// <param name="IsReadable">Indicates whether the QR code was successfully decoded.</param>
    /// <param name="PayloadMatches">
    /// Indicates whether the decoded payload matches the expected content.
    /// </param>
    /// <param name="DecodedPayload">
    /// The decoded text, or null when the QR code could not be read.
    /// </param>
    public sealed record VerificationResult(
        bool IsReadable,
        bool PayloadMatches,
        string? DecodedPayload);

    /// <summary>
    /// Decodes a PNG QR code image and compares its content with the expected payload.
    /// </summary>
    /// <param name="pngBytes">PNG image data containing the QR code.</param>
    /// <param name="expectedPayload">Expected text encoded in the QR code.</param>
    /// <returns>
    /// Verification result containing readability and payload comparison information.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when the image data is null.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Thrown when the expected payload is empty or the PNG data is empty.
    /// </exception>
    public VerificationResult Verify(
        byte[] pngBytes,
        string expectedPayload)
    {
        ArgumentNullException.ThrowIfNull(pngBytes);

        ArgumentException.ThrowIfNullOrWhiteSpace(
            expectedPayload);

        if (pngBytes.Length == 0)
        {
            throw new ArgumentException(
                "PNG-файл пуст.",
                nameof(pngBytes));
        }

        using var image = Image.Load<Rgba32>(pngBytes);

        var reader = new BarcodeReader<Rgba32>();

        var result = reader.Decode(image);

        if (result is null)
        {
            return new VerificationResult(
                false,
                false,
                null);
        }

        var matches = string.Equals(
            result.Text,
            expectedPayload,
            StringComparison.Ordinal);

        return new VerificationResult(
            true,
            matches,
            result.Text);
    }
}
