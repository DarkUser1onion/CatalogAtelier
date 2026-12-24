namespace QrCatalogGenerator.Services.Excel;

/// <summary>
/// Describes the result of an Excel export operation.
/// </summary>
public sealed record ExcelExportResult(
    string FilePath,
    int ExportedProducts,
    int GeneratedQrCodes);