namespace QrCatalogGenerator.Services.Excel;

/// <summary>
/// Describes the result of an Excel export operation.
/// </summary>
/// <param name="FilePath">Full path to the generated Excel workbook.</param>
/// <param name="ExportedProducts">Number of products written to the workbook.</param>
/// <param name="GeneratedQrCodes">Number of QR code images generated for the export.</param>
public sealed record ExcelExportResult(
    string FilePath,
    int ExportedProducts,
    int GeneratedQrCodes);
