using QrCatalogGenerator.Models;

namespace QrCatalogGenerator.Services.Excel;

/// <summary>
/// Contains the products, validation issues, and row statistics
/// produced by an Excel import operation.
/// </summary>
/// <param name="Products">Successfully imported products.</param>
/// <param name="Issues">Validation issues found in the source workbook.</param>
/// <param name="TotalRows">
/// Number of non-empty data rows processed, excluding the header row.
/// </param>
public sealed record ExcelImportResult(
    IReadOnlyList<Product> Products,
    IReadOnlyList<ExcelImportIssue> Issues,
    int TotalRows)
{
    /// <summary>
    /// Gets the number of successfully imported products.
    /// </summary>
    public int ImportedRows => Products.Count;

    /// <summary>
    /// Gets the number of skipped rows containing validation issues.
    /// </summary>
    public int SkippedRows => Issues.Count;

    /// <summary>
    /// Gets a value indicating whether any validation issues were found.
    /// </summary>
    public bool HasIssues => Issues.Count > 0;
}

/// <summary>
/// Describes a validation issue found in a specific Excel worksheet row.
/// </summary>
/// <param name="RowNumber">The original worksheet row number.</param>
/// <param name="Message">Description of the validation issue.</param>
public sealed record ExcelImportIssue(
    int RowNumber,
    string Message);
