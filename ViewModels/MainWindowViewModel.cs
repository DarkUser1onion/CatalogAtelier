using System.Collections.ObjectModel;
using Avalonia.Media.Imaging;
using QrCatalogGenerator.Models;
using QrCatalogGenerator.Services.Excel;
using QrCatalogGenerator.Services.Qr;

namespace QrCatalogGenerator.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly ExcelImportService _excelImportService;
    private readonly QrCodeService _qrCodeService;
    private readonly ExcelExportService _excelExportService;

    public ObservableCollection<Product> Products { get; } = new();

    private Product? _selectedProduct;

    public Product? SelectedProduct
    {
        get => _selectedProduct;
        set
        {
            if (SetProperty(ref _selectedProduct, value))
                UpdatePreview();
        }
    }

    private Bitmap? _previewImage;

    public Bitmap? PreviewImage
    {
        get => _previewImage;
        private set => SetProperty(ref _previewImage, value);
    }

    private string _previewPayload = "Выберите товар для просмотра QR-кода.";

    public string PreviewPayload
    {
        get => _previewPayload;
        private set => SetProperty(ref _previewPayload, value);
    }

    private string _statusMessage = "Загрузите Excel-файл для начала работы.";

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    private string _sourceFileName = "Файл не загружен";

    public string SourceFileName
    {
        get => _sourceFileName;
        private set => SetProperty(ref _sourceFileName, value);
    }

    private int _importedCount;

    public int ImportedCount
    {
        get => _importedCount;
        private set => SetProperty(ref _importedCount, value);
    }

    private int _skippedCount;

    public int SkippedCount
    {
        get => _skippedCount;
        private set => SetProperty(ref _skippedCount, value);
    }

    private bool _isBusy;

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (SetProperty(ref _isBusy, value))
            {
                OnPropertyChanged(nameof(CanImport));
                OnPropertyChanged(nameof(CanExport));
            }
        }
    }

    public bool CanImport => !IsBusy;

    public bool CanExport => !IsBusy && Products.Count > 0;

    public MainWindowViewModel()
    {
        _excelImportService = new ExcelImportService();

        _qrCodeService = new QrCodeService();

        _excelExportService = new ExcelExportService(
            _qrCodeService);
    }

    /// <summary>
    /// Imports products from an Excel workbook.
    /// </summary>
    public async Task ImportAsync(string filePath)
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            StatusMessage = "Импортируем товары из Excel...";

            var result = await Task.Run(
                () => _excelImportService.Import(filePath));

            Products.Clear();

            foreach (var product in result.Products)
                Products.Add(product);

            ImportedCount = result.ImportedRows;
            SkippedCount = result.SkippedRows;
            SourceFileName = Path.GetFileName(filePath);

            OnPropertyChanged(nameof(CanExport));

            SelectedProduct = Products.FirstOrDefault();

            StatusMessage =
                $"Импорт завершён. Загружено: {ImportedCount}. " +
                $"Пропущено: {SkippedCount}.";

            if (ImportedCount == 0)
            {
                StatusMessage += " Нет товаров для генерации QR-кодов.";
            }
        }
        catch (Exception exception)
        {
            StatusMessage = $"Ошибка импорта: {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Exports the imported products with QR images.
    /// </summary>
    public async Task ExportAsync(string outputPath)
    {
        if (IsBusy || Products.Count == 0)
            return;

        try
        {
            IsBusy = true;
            StatusMessage = "Создаём Excel с QR-кодами...";

            var productsSnapshot = Products.ToList();

            var result = await Task.Run(
                () => _excelExportService.Export(
                    productsSnapshot,
                    outputPath));

            StatusMessage =
                $"Экспорт завершён! Создано QR-кодов: " +
                $"{result.GeneratedQrCodes}. " +
                $"Файл: {result.FilePath}";
        }
        catch (Exception exception)
        {
            StatusMessage = $"Ошибка экспорта: {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void UpdatePreview()
    {
        PreviewImage?.Dispose();
        PreviewImage = null;

        if (SelectedProduct is null)
        {
            PreviewPayload = "Выберите товар для просмотра QR-кода.";
            return;
        }

        try
        {
            var payload = _qrCodeService.CreatePayload(
                SelectedProduct);

            var imageBytes = _qrCodeService.GeneratePng(
                SelectedProduct);

            using var stream = new MemoryStream(imageBytes);

            PreviewImage = new Bitmap(stream);
            PreviewPayload = payload;
        }
        catch (Exception exception)
        {
            PreviewPayload =
                $"Не удалось создать QR-код: {exception.Message}";
        }
    }
}