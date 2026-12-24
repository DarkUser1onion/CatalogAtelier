using ClosedXML.Excel;
using ClosedXML.Excel.Drawings;
using QrCatalogGenerator.Models;
using QrCatalogGenerator.Services.Qr;

namespace QrCatalogGenerator.Services.Excel;

/// <summary>
/// Exports product catalogs with embedded QR code images.
/// </summary>
public sealed class ExcelExportService
{
    private const int QrImageSize = 100;
    private const double QrRowHeight = 78;

    private readonly QrCodeService _qrCodeService;

    public ExcelExportService(QrCodeService qrCodeService)
    {
        _qrCodeService = qrCodeService
            ?? throw new ArgumentNullException(nameof(qrCodeService));
    }

    /// <summary>
    /// Exports products into a new Excel workbook.
    /// </summary>
    public ExcelExportResult Export(
        IReadOnlyList<Product> products,
        string outputPath,
        int pixelsPerModule = 8,
        string errorCorrection = "M")
    {
        ArgumentNullException.ThrowIfNull(products);

        if (products.Count == 0)
        {
            throw new InvalidOperationException(
                "Нет товаров для экспорта.");
        }

        if (string.IsNullOrWhiteSpace(outputPath))
        {
            throw new ArgumentException(
                "Путь сохранения не указан.",
                nameof(outputPath));
        }

        if (!string.Equals(
                Path.GetExtension(outputPath),
                ".xlsx",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new NotSupportedException(
                "Экспорт поддерживает только формат .xlsx.");
        }

        var fullPath = Path.GetFullPath(outputPath);
        var directory = Path.GetDirectoryName(fullPath);

        if (string.IsNullOrEmpty(directory))
        {
            throw new InvalidOperationException(
                "Не удалось определить папку сохранения.");
        }

        Directory.CreateDirectory(directory);

        using var workbook = new XLWorkbook();

        var worksheet = workbook.Worksheets.Add("Каталог");

        WriteHeaders(worksheet);

        for (var index = 0; index < products.Count; index++)
        {
            var product = products[index];
            var row = index + 2;

            WriteProduct(worksheet, row, product);

            AddQrCode(
                worksheet,
                row,
                product,
                index,
                pixelsPerModule,
                errorCorrection);
        }

        ApplyFormatting(worksheet, products.Count);

        workbook.SaveAs(fullPath);

        return new ExcelExportResult(
            fullPath,
            products.Count,
            products.Count);
    }

    private static void WriteHeaders(IXLWorksheet worksheet)
    {
        var headers = new[]
        {
            "№",
            "Бренд",
            "Наименование",
            "Пол",
            "QR-код"
        };

        for (var column = 0; column < headers.Length; column++)
        {
            worksheet.Cell(1, column + 1).Value = headers[column];
        }
    }

    private static void WriteProduct(
        IXLWorksheet worksheet,
        int row,
        Product product)
    {
        worksheet.Cell(row, 1).Value = product.Number;
        worksheet.Cell(row, 2).Value = product.Brand;
        worksheet.Cell(row, 3).Value = product.Name;
        worksheet.Cell(row, 4).Value = product.Gender;
    }

	private void AddQrCode(
        IXLWorksheet worksheet,
        int row,
        Product product,
        int index,
        int pixelsPerModule,
        string errorCorrection)
    {
        var imageBytes = _qrCodeService.GeneratePng(
            product,
            pixelsPerModule,
            errorCorrection);

            using var imageStream = new MemoryStream(imageBytes);

        worksheet
            .AddPicture(
                imageStream,
                XLPictureFormat.Png,
                $"QR_{index + 1:D5}")
            .MoveTo(worksheet.Cell(row, 5))
            .WithSize(QrImageSize, QrImageSize);
    }

    private static void ApplyFormatting(
        IXLWorksheet worksheet,
        int productCount)
    {
        var lastRow = productCount + 1;

        var headerRange = worksheet.Range(1, 1, 1, 5);

        headerRange.Style.Font.Bold = true;
        headerRange.Style.Font.FontColor = XLColor.White;
        headerRange.Style.Fill.BackgroundColor =
            XLColor.FromHtml("#263445");

        headerRange.Style.Alignment.Horizontal =
            XLAlignmentHorizontalValues.Center;

        headerRange.Style.Alignment.Vertical =
            XLAlignmentVerticalValues.Center;

        worksheet.Row(1).Height = 25;

        worksheet.Column(1).Width = 10;
        worksheet.Column(2).Width = 25;
        worksheet.Column(3).Width = 35;
        worksheet.Column(4).Width = 12;
        worksheet.Column(5).Width = 18;

        worksheet.Column(1).Style.Alignment.Horizontal =
            XLAlignmentHorizontalValues.Center;

        worksheet.Column(4).Style.Alignment.Horizontal =
            XLAlignmentHorizontalValues.Center;

        for (var row = 2; row <= lastRow; row++)
        {
            worksheet.Row(row).Height = QrRowHeight;

            worksheet.Cell(row, 5).Style.Alignment.Horizontal =
                XLAlignmentHorizontalValues.Center;

            worksheet.Cell(row, 5).Style.Alignment.Vertical =
                XLAlignmentVerticalValues.Center;
        }

        worksheet.Range(1, 1, lastRow, 5).SetAutoFilter();

    }
}
