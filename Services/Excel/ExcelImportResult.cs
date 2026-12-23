using QrCatalogGenerator.Models;
using System.Collections.Generic;

namespace QrCatalogGenerator.Services.Excel;

/// <summary>
/// Contains the result of an Excel import operation.
/// </summary>
public sealed record ExcelImportResult(
    IReadOnlyList<Product> Products,
    IReadOnlyList<ExcelImportIssue> Issues,
    int TotalRows)
{
    public int ImportedRows => Products.Count;

    public int SkippedRows => Issues.Count;

    public bool HasIssues => Issues.Count > 0;
}

/// <summary>
/// Describes a validation issue found in an Excel row.
/// </summary>
public sealed record ExcelImportIssue(
    int RowNumber,
    string Message);