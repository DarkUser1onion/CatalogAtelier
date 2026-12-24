using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using ZXing.ImageSharp;

namespace QrCatalogGenerator.Services.Qr;

public sealed class QrVerificationService
{
    public sealed record VerificationResult(
        bool IsReadable,
        bool PayloadMatches,
        string? DecodedPayload);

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
