using ClosedXML.Excel;
using QrCatalogGenerator.Models;

namespace QrCatalogGenerator.Services.Excel;

/// <summary>
/// Imports product data from Excel workbooks.
/// </summary>
public sealed class ExcelImportService
{
    private static readonly string[] NumberHeaders =
        ["№", "НОМЕР", "NUMBER", "NO"];

    private static readonly string[] BrandHeaders =
        ["БРЕНД", "BRAND"];

    private static readonly string[] NameHeaders =
        ["НАИМЕНОВАНИЕ", "НАЗВАНИЕ", "NAME", "PRODUCT"];

    private static readonly string[] GenderHeaders =
        ["ПОЛ", "GENDER"];

    /// <summary>
    /// Imports products from an XLSX file.
    /// </summary>
    /// <param name="filePath">Path to the source workbook.</param>
    /// <returns>Imported products and validation issues.</returns>
    public ExcelImportResult Import(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException(
                "Путь к файлу не может быть пустым.",
                nameof(filePath));
        }

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException(
                "Excel-файл не найден.",
                filePath);
        }

        if (!string.Equals(
                Path.GetExtension(filePath),
                ".xlsx",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new NotSupportedException(
                "Поддерживаются только файлы формата .xlsx.");
        }

        using var workbook = new XLWorkbook(filePath);

        var worksheet = workbook.Worksheets.FirstOrDefault();

        if (worksheet is null)
        {
            throw new InvalidDataException(
                "Excel-файл не содержит листов.");
        }

        var headerRow = worksheet.FirstRowUsed();

        if (headerRow is null)
        {
            throw new InvalidDataException(
                "Excel-файл пуст.");
        }

        var numberColumn = FindColumn(headerRow, NumberHeaders);
        var brandColumn = FindColumn(headerRow, BrandHeaders);
        var nameColumn = FindColumn(headerRow, NameHeaders);
        var genderColumn = FindColumn(headerRow, GenderHeaders);

        ValidateHeaders(
            numberColumn,
            brandColumn,
            nameColumn,
            genderColumn);

        var products = new List<Product>();
        var issues = new List<ExcelImportIssue>();

        var lastRowNumber = worksheet.LastRowUsed()?.RowNumber()
                            ?? headerRow.RowNumber();

        var totalRows = 0;

        for (var rowNumber = headerRow.RowNumber() + 1;
             rowNumber <= lastRowNumber;
             rowNumber++)
        {
            var numberText = ReadCell(
                worksheet, rowNumber, numberColumn);

            var brand = ReadCell(
                worksheet, rowNumber, brandColumn);

            var name = ReadCell(
                worksheet, rowNumber, nameColumn);

            var gender = ReadCell(
                worksheet, rowNumber, genderColumn);

            // Ignore completely empty rows.
            if (string.IsNullOrWhiteSpace(numberText) &&
                string.IsNullOrWhiteSpace(brand) &&
                string.IsNullOrWhiteSpace(name) &&
                string.IsNullOrWhiteSpace(gender))
            {
                continue;
            }

            totalRows++;

            var errors = new List<string>();

            if (!int.TryParse(numberText, out var number))
            {
                errors.Add("Некорректный номер товара.");
            }

            if (string.IsNullOrWhiteSpace(brand))
            {
                errors.Add("Не указан бренд.");
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                errors.Add("Не указано наименование.");
            }

            if (string.IsNullOrWhiteSpace(gender))
            {
                errors.Add("Не указан пол.");
            }

            if (errors.Count > 0)
            {
                issues.Add(new ExcelImportIssue(
                    rowNumber,
                    string.Join(" ", errors)));

                continue;
            }

            products.Add(new Product
            {
                Number = number,
                Brand = brand,
                Name = name,
                Gender = gender
            });
        }

        return new ExcelImportResult(
            products,
            issues,
            totalRows);
    }

    private static string ReadCell(
        IXLWorksheet worksheet,
        int row,
        int column)
    {
        return worksheet
            .Cell(row, column)
            .GetString()
            .Trim();
    }

    private static int FindColumn(
        IXLRow headerRow,
        string[] aliases)
    {
        foreach (var cell in headerRow.CellsUsed())
        {
            var header = NormalizeHeader(cell.GetString());

            if (aliases.Any(alias =>
                    NormalizeHeader(alias) == header))
            {
                return cell.Address.ColumnNumber;
            }
        }

        return 0;
    }

    private static string NormalizeHeader(string value)
    {
        return string.Concat(
            value.Where(character => !char.IsWhiteSpace(character)))
            .ToUpperInvariant();
    }

    private static void ValidateHeaders(
        int number,
        int brand,
        int name,
        int gender)
    {
        var missing = new List<string>();

        if (number == 0)
            missing.Add("№");

        if (brand == 0)
            missing.Add("Бренд");

        if (name == 0)
            missing.Add("Наименование");

        if (gender == 0)
            missing.Add("Пол");

        if (missing.Count > 0)
        {
            throw new InvalidDataException(
                $"Отсутствуют обязательные столбцы: " +
                $"{string.Join(", ", missing)}.");
        }
    }
}