using System.Collections.ObjectModel;
using System.Globalization;
using Avalonia.Media.Imaging;

using QrCatalogGenerator.Models;
using QrCatalogGenerator.Services.Excel;
using QrCatalogGenerator.Services.Qr;
using QrCatalogGenerator.Services.Settings;
using QrCatalogGenerator.Services.Theme;

using CommunityToolkit.Mvvm.Input;
using QrCatalogGenerator.ViewModels.Pages;

namespace QrCatalogGenerator.ViewModels;

/// Provides the main application state and coordinates catalog operations, QR generation, settings, and page navigation.
public partial class MainWindowViewModel : ViewModelBase
{
    private readonly ExcelImportService _excelImportService;
	private readonly QrVerificationService _qrVerificationService;
    private readonly QrCodeService _qrCodeService;
    private readonly ExcelExportService _excelExportService;
    private readonly SettingsService _settingsService;
    private readonly ThemeService _themeService;
    private readonly AppSettings _settings;

    /// Gets the observable collection of products currently loaded in the catalog.
    public ObservableCollection<Product> Products { get; } = new();
    /// Gets whether the catalog contains no products and the application is not busy.
    public bool IsCatalogEmpty => Products.Count == 0 && !IsBusy;

    /// Gets the available application theme names.
    public IReadOnlyList<string> ThemeOptions { get; } =
    [
        "Editorial", "Carbon", "Swiss", "Glass"
    ];

    /// Gets the available interface accent colors.
    public IReadOnlyList<string> AccentOptions { get; } =
    [
        "Olive", "Cobalt", "Terracotta", "Plum", "Amber"
    ];

    /// Gets the available interface density options.
    public IReadOnlyList<string> DensityOptions { get; } =
    [
        "Compact", "Comfortable", "Spacious"
    ];

    /// Gets the available native window effect modes.
    public IReadOnlyList<string> WindowEffectOptions { get; } =
    [
        "Opaque", "Acrylic", "Transparent"
    ];

    /// Gets the available interface scale options.
    public IReadOnlyList<string> ScaleOptions { get; } =
    [
        "90%", "100%", "110%", "125%"
    ];

    /// Gets the available QR code pixel-per-module values.
    public IReadOnlyList<int> QrPixelOptions { get; } =
    [
        4, 6, 8, 10, 12, 16, 20
    ];

    private Product? _selectedProduct;

    /// Gets or sets the currently selected catalog product. Changing the selection updates the QR preview.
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

	/// Gets the generated QR code image for the selected product, if available.
	public Bitmap? PreviewImage
	{
	    get => _previewImage;
	    private set
	    {
	        if (SetProperty(ref _previewImage, value))
	            OnPropertyChanged(nameof(IsPreviewEmpty));
	    }
	}

	/// Gets whether a QR preview image is currently unavailable.
	public bool IsPreviewEmpty => PreviewImage is null;

    private string _previewPayload =
        "Выберите товар для просмотра QR-кода.";

    /// Gets the textual data encoded in the currently selected product QR code.
    public string PreviewPayload
    {
        get => _previewPayload;
        private set => SetProperty(ref _previewPayload, value);
    }

    private string _previewVerificationStatus =
        "Ожидает проверки QR-кода.";

    /// Gets the status of the automatic QR readability and payload verification.
    public string PreviewVerificationStatus
    {
        get => _previewVerificationStatus;
        private set => SetProperty(
            ref _previewVerificationStatus,
            value);
    }

    private string _statusMessage =
        "Загрузите Excel-файл для начала работы.";

    /// Gets the current application status or operation result message.
    public string StatusMessage
    {
        get => _statusMessage;
        private set
        {
            if (SetProperty(ref _statusMessage, value))
            {
                OnPropertyChanged(nameof(IsStatusError));
                OnPropertyChanged(nameof(IsStatusWarning));
                OnPropertyChanged(nameof(IsStatusSuccess));
            }
        }
    }

    /// Gets whether the current status message represents an error.
    public bool IsStatusError =>
        StatusMessage.StartsWith("Ошибка", StringComparison.OrdinalIgnoreCase) ||
        StatusMessage.StartsWith("Не удалось", StringComparison.OrdinalIgnoreCase) ||
        StatusMessage.StartsWith("Файл не найден", StringComparison.OrdinalIgnoreCase) ||
        StatusMessage.StartsWith("Нет разрешения", StringComparison.OrdinalIgnoreCase) ||
        StatusMessage.StartsWith("Неподдерживаемый", StringComparison.OrdinalIgnoreCase) ||
        StatusMessage.StartsWith("Некорректная структура", StringComparison.OrdinalIgnoreCase);

    /// Gets whether the import result contains skipped product rows.
    public bool IsStatusWarning =>
        StatusMessage.StartsWith("Импорт завершён", StringComparison.OrdinalIgnoreCase)
        && SkippedCount > 0;

    /// Gets whether the current import or export operation completed successfully without warnings.
    public bool IsStatusSuccess =>
        !IsStatusError &&
        !IsStatusWarning &&
        (StatusMessage.StartsWith("Импорт завершён", StringComparison.OrdinalIgnoreCase) ||
         StatusMessage.StartsWith("Экспорт завершён", StringComparison.OrdinalIgnoreCase));

    private string _sourceFileName = "Файл не загружен";

    /// Gets the name of the source Excel file selected for import.
    public string SourceFileName
    {
        get => _sourceFileName;
        private set => SetProperty(ref _sourceFileName, value);
    }

    private int _importedCount;

    /// Gets the number of successfully imported product records.
    public int ImportedCount
    {
        get => _importedCount;
        private set => SetProperty(ref _importedCount, value);
    }

    private int _skippedCount;

    /// Gets the number of product rows skipped because of validation issues.
    public int SkippedCount
    {
        get => _skippedCount;
        private set => SetProperty(ref _skippedCount, value);
    }

    private bool _isBusy;

    /// Gets whether an import or export operation is currently in progress.
    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (SetProperty(ref _isBusy, value))
            {
				OnPropertyChanged(nameof(IsCatalogEmpty));
				OnPropertyChanged(nameof(CanImport));
				OnPropertyChanged(nameof(CanExport));
            }
        }
    }

    /// Gets whether an Excel import operation can currently be started.
    public bool CanImport => !IsBusy;

    /// Gets whether export is available because the application is idle and the catalog contains products.
    public bool CanExport => !IsBusy && Products.Count > 0;

    private int _selectedQrPixelsPerModule = 8;

    /// Gets or sets the number of pixels per QR code module. Changing the value updates the preview and saves the setting.
    public int SelectedQrPixelsPerModule
    {
        get => _selectedQrPixelsPerModule;
        set
        {
            if (SetProperty(ref _selectedQrPixelsPerModule, value))
            {
                _settings.QrPixelsPerModule = value;

                UpdatePreview();
                SaveSettings();
            }
        }
    }

    // Appearance settings

    /// Gets or sets the selected application theme.
    public string SelectedTheme
    {
        get => _settings.Theme;
        set
        {
            if (_settings.Theme == value)
                return;

            _settings.Theme = value;
            OnPropertyChanged();

            ApplyAndSaveSettings();
        }
    }

    /// Gets or sets the selected interface accent color.
    public string SelectedAccentColor
    {
        get => _settings.AccentColor;
        set
        {
            if (_settings.AccentColor == value)
                return;

            _settings.AccentColor = value;
            OnPropertyChanged();

            ApplyAndSaveSettings();
        }
    }

    /// Gets or sets the selected interface density.
    public string SelectedDensity
    {
        get => _settings.UiDensity;
        set
        {
            if (_settings.UiDensity == value)
                return;

            _settings.UiDensity = value;
            OnPropertyChanged();

            SaveSettings();
        }
    }

    /// Gets or sets the selected native window effect mode.
    public string SelectedWindowEffect
    {
        get => _settings.WindowEffect;
        set
        {
            if (_settings.WindowEffect == value)
                return;

            _settings.WindowEffect = value;
            OnPropertyChanged();

            SaveSettings();
        }
    }

    /// Gets or sets the application window surface opacity, normalized to the supported range.
    public double SurfaceOpacity
    {
        get => _settings.SurfaceOpacity;
        set
        {
            var normalized = Math.Clamp(value, 0.65, 1.0);

            if (Math.Abs(_settings.SurfaceOpacity - normalized) < 0.001)
                return;

            _settings.SurfaceOpacity = normalized;
            OnPropertyChanged();

            ApplyAndSaveSettings();
        }
    }

    /// Gets or sets the interface scale represented as a percentage string.
    public string SelectedScale
    {
        get => $"{_settings.UiScale * 100:0}%";
        set
        {
            if (!double.TryParse(
                value.TrimEnd('%'),
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out var scale))
                return;

            _settings.UiScale = scale / 100.0;
            OnPropertyChanged();

            SaveSettings();
        }
    }

    /// Gets or sets whether the window blur effect is enabled.
    public bool EnableBlur
    {
        get => _settings.EnableBlur;
        set
        {
            if (_settings.EnableBlur == value)
                return;

            _settings.EnableBlur = value;
            OnPropertyChanged();

            SaveSettings();
        }
    }

    /// Gets or sets whether interface animations are enabled.
    public bool EnableAnimations
    {
        get => _settings.EnableAnimations;
        set
        {
            if (_settings.EnableAnimations == value)
                return;

            _settings.EnableAnimations = value;
            OnPropertyChanged();

            SaveSettings();
        }
    }

    /// Gets or sets whether rounded interface corners are enabled.
    public bool RoundedCorners
    {
        get => _settings.RoundedCorners;
        set
        {
            if (_settings.RoundedCorners == value)
                return;

            _settings.RoundedCorners = value;
            OnPropertyChanged();

            SaveSettings();
        }
    }

    /// Gets or sets whether the navigation sidebar is visible.
    public bool ShowSidebar
    {
        get => _settings.ShowSidebar;
        set
        {
            if (_settings.ShowSidebar == value)
                return;

            _settings.ShowSidebar = value;
            OnPropertyChanged();

            SaveSettings();
        }
    }

    // Constructors

    /// Initializes the main view model using default application services and settings.
    public MainWindowViewModel()
        : this(
            new SettingsService(),
            new ThemeService(),
            new AppSettings())
    {
    }

    /// Initializes the main view model using the supplied application services and settings.
    /// <param name="settingsService">Service responsible for loading and saving application settings.</param>
    /// <param name="themeService">Service responsible for applying application themes.</param>
    /// <param name="settings">Application settings shared by the main view model and its page view models.</param>
    /// <exception cref="ArgumentNullException">Thrown when one of the supplied dependencies is null.</exception>
    public MainWindowViewModel(
        SettingsService settingsService,
        ThemeService themeService,
        AppSettings settings)
    {
        _settingsService = settingsService
            ?? throw new ArgumentNullException(nameof(settingsService));

        _themeService = themeService
            ?? throw new ArgumentNullException(nameof(themeService));

        _settings = settings
            ?? throw new ArgumentNullException(nameof(settings));

        _excelImportService = new ExcelImportService();

        _qrCodeService = new QrCodeService();
        _qrVerificationService = new QrVerificationService();

        _excelExportService = new ExcelExportService(
            _qrCodeService);

        _selectedQrPixelsPerModule = _settings.QrPixelsPerModule;

        _appearancePageViewModel = new AppearancePageViewModel(
            _settings,
            _settingsService,
            _themeService);

		_qrSettingsPageViewModel = new QrSettingsPageViewModel(
		    _settings,
		    _settingsService,
		    size =>
		    {
		        SelectedQrPixelsPerModule = size;
		    },
		    () =>
		    {
		        UpdatePreview();
		    });

        _generalSettingsPageViewModel =
            new GeneralSettingsPageViewModel(_settingsService);

        // Navigation commands

        NavigateToCatalogCommand =
            new RelayCommand(NavigateToCatalog);

        NavigateToAppearanceCommand =
            new RelayCommand(NavigateToAppearance);

        NavigateToQrSettingsCommand =
            new RelayCommand(NavigateToQrSettings);

        NavigateToGeneralSettingsCommand =
            new RelayCommand(NavigateToGeneralSettings);

        // Initial page

        NavigateToCatalog();
    }

    // Excel import

    /// Imports products from an Excel workbook and updates the catalog and import status.
    /// <param name="filePath">Path to the source XLSX workbook.</param>
    /// <returns>A task representing the asynchronous import operation.</returns>
    public async Task ImportAsync(string filePath)
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            StatusMessage = "Импортируем каталог из Excel...";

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

            var summary =
                $"Импорт завершён. Загружено: {ImportedCount}. " +
                $"Пропущено: {SkippedCount}.";

            if (ImportedCount == 0)
            {
                summary += " Нет товаров для генерации QR-кодов.";
            }

            if (result.HasIssues)
            {
                var issueLines = result.Issues
                    .Take(5)
                    .Select(issue =>
                        $"Строка {issue.RowNumber}: {issue.Message}")
                    .ToList();

                var remaining = result.Issues.Count - issueLines.Count;

                if (remaining > 0)
                {
                    issueLines.Add($"И ещё ошибок: {remaining}.");
                }

                StatusMessage =
                    summary + Environment.NewLine +
                    string.Join(Environment.NewLine, issueLines);
            }
            else
            {
                StatusMessage = summary;
            }

            if (ImportedCount == 0)
                StatusMessage += " Нет товаров для генерации QR-кодов.";
        }
		catch (Exception exception)
		{
		    StatusMessage = exception switch
		    {
		        FileNotFoundException =>
		            "Файл не найден. Возможно, он был перемещён или удалён.",

		        UnauthorizedAccessException =>
		            "Нет разрешения на чтение этого файла.",

		        NotSupportedException =>
		            "Неподдерживаемый формат. Выбери файл .xlsx.",

		        InvalidDataException =>
		            $"Некорректная структура Excel-файла: {exception.Message}",

		        IOException =>
		            $"Не удалось прочитать файл: {exception.Message}",

		        _ =>
		            "Не удалось импортировать Excel-файл. " +
		            $"Возможно, файл повреждён. Подробности: {exception.Message}"
		    };
		}
        finally
        {
            IsBusy = false;
        }
    }

    // Excel export

    /// Exports the currently loaded products into a new Excel workbook with embedded QR code images.
    /// <param name="outputPath">Path where the generated XLSX workbook will be saved.</param>
    /// <returns>A task representing the asynchronous export operation.</returns>
    public async Task ExportAsync(string outputPath)
    {
        if (IsBusy || Products.Count == 0)
            return;

        try
        {
            IsBusy = true;
            StatusMessage = "Создаём Excel с QR-кодами...";

			var productsSnapshot = Products.ToList();
			var qrSize = SelectedQrPixelsPerModule;
			var errorCorrection = _settings.QrErrorCorrection;
			var dataFormat = _settings.QrDataFormat;

			var result = await Task.Run(
			    () => _excelExportService.Export(
			        productsSnapshot,
			        outputPath,
			        qrSize,
			        errorCorrection,
			        dataFormat));

            StatusMessage =
                $"Экспорт завершён! Создано QR-кодов: " +
                $"{result.GeneratedQrCodes}. Файл: {result.FilePath}";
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

    // QR preview

	private void UpdatePreview()
	{
	    var previousImage = PreviewImage;

	    PreviewImage = null;
	    previousImage?.Dispose();

	    if (SelectedProduct is null)
	    {
	        PreviewPayload = "Выберите товар для просмотра QR-кода.";
	        PreviewVerificationStatus = "Нет данных для проверки.";
	        return;
	    }

	    try
	    {
	        var product = SelectedProduct;

	        var payload = _qrCodeService.CreatePayload(
	            product,
	            _settings.QrDataFormat);

	        var imageBytes = _qrCodeService.GeneratePng(
	            product,
	            SelectedQrPixelsPerModule,
	            _settings.QrErrorCorrection,
	            _settings.QrDataFormat);

	        if (imageBytes.Length == 0)
	        {
	            throw new InvalidOperationException(
	                "Генератор вернул пустое изображение.");
	        }

	        // Verify that the generated QR can be decoded.
	        try
	        {
	            var verification = _qrVerificationService.Verify(
	                imageBytes,
	                payload);

	            PreviewVerificationStatus =
	                !verification.IsReadable
	                    ? "QR-код не удалось прочитать."
	                    : verification.PayloadMatches
	                        ? "Проверка пройдена: данные совпадают."
	                        : "Ошибка: прочитанные данные не совпадают.";
	        }
	        catch (Exception verificationException)
	        {
	            PreviewVerificationStatus =
	                $"Ошибка проверки: {verificationException.Message}";
	        }

	        using var stream = new MemoryStream(
	            imageBytes,
	            writable: false);

	        var bitmap = new Bitmap(stream);

	        PreviewImage = bitmap;
	        PreviewPayload = payload;
	    }
	    catch (Exception exception)
	    {
	        PreviewPayload =
	            $"Ошибка генерации QR-кода:\n{exception.Message}";

	        PreviewVerificationStatus =
	            "Проверка не выполнена.";
	    }
	}

    // Settings persistence
    private void ApplyAndSaveSettings()
    {
        try
        {
            _themeService.Apply(_settings);
            _settingsService.Save(_settings);
        }
        catch (Exception exception)
        {
            StatusMessage =
                $"Не удалось применить настройки: {exception.Message}";
        }
    }

    private void SaveSettings()
    {
        try
        {
            _settingsService.Save(_settings);
        }
        catch (Exception exception)
        {
            StatusMessage =
                $"Не удалось сохранить настройки: {exception.Message}";
        }
    }

    // Page ViewModels

    private AppearancePageViewModel _appearancePageViewModel = null!;
    private QrSettingsPageViewModel _qrSettingsPageViewModel = null!;
    private GeneralSettingsPageViewModel _generalSettingsPageViewModel = null!;

    // Navigation state

    private ViewModelBase _currentPageViewModel = null!;

    /// Gets the view model associated with the currently displayed application page.
    public ViewModelBase CurrentPageViewModel
    {
        get => _currentPageViewModel;
        private set => SetProperty(
            ref _currentPageViewModel,
            value);
    }

    private string _currentPageTitle = "Каталог";

    /// Gets the title of the currently displayed application page.
    public string CurrentPageTitle
    {
        get => _currentPageTitle;
        private set => SetProperty(ref _currentPageTitle, value);
    }

    private string _currentPageSubtitle =
        "Управление товарами и генерация QR-кодов.";

    /// Gets the subtitle of the currently displayed application page.
    public string CurrentPageSubtitle
    {
        get => _currentPageSubtitle;
        private set => SetProperty(ref _currentPageSubtitle, value);
    }

    private bool _isCatalogPage = true;

    /// Gets whether the catalog page is currently active.
    public bool IsCatalogPage
    {
        get => _isCatalogPage;
        private set => SetProperty(ref _isCatalogPage, value);
    }

    private bool _isAppearancePage;

    /// Gets whether the appearance page is currently active.
    public bool IsAppearancePage
    {
        get => _isAppearancePage;
        private set => SetProperty(ref _isAppearancePage, value);
    }

    private bool _isQrSettingsPage;

    /// Gets whether the QR settings page is currently active.
    public bool IsQrSettingsPage
    {
        get => _isQrSettingsPage;
        private set => SetProperty(ref _isQrSettingsPage, value);
    }

    private bool _isGeneralSettingsPage;

    /// Gets whether the general settings page is currently active.
    public bool IsGeneralSettingsPage
    {
        get => _isGeneralSettingsPage;
        private set => SetProperty(ref _isGeneralSettingsPage, value);
    }

    // Navigation commands

    /// Gets the command that navigates to the catalog page.
    public RelayCommand NavigateToCatalogCommand { get; }

    /// Gets the command that navigates to the appearance settings page.
    public RelayCommand NavigateToAppearanceCommand { get; }

    /// Gets the command that navigates to the QR settings page.
    public RelayCommand NavigateToQrSettingsCommand { get; }

    /// Gets the command that navigates to the general settings page.
    public RelayCommand NavigateToGeneralSettingsCommand { get; }

    private void NavigateToCatalog()
    {
        SelectedQrPixelsPerModule = _settings.QrPixelsPerModule;

        UpdatePreview();

        SetCurrentPage(
            this,
            "Каталог",
            "Управление товарами и генерация QR-кодов.",
            "Catalog");
    }

    private void NavigateToAppearance()
    {
        SetCurrentPage(
            _appearancePageViewModel,
            "Оформление",
            "Персонализация интерфейса Catalog Atelier.",
            "Appearance");
    }

    private void NavigateToQrSettings()
    {
        SetCurrentPage(
            _qrSettingsPageViewModel,
            "QR Editor",
            "Параметры генерации и обработки QR-кодов.",
            "Qr");
    }

    private void NavigateToGeneralSettings()
    {
        SetCurrentPage(
            _generalSettingsPageViewModel,
            "Настройки",
            "Информация о приложении и конфигурации.",
            "Settings");
    }

    private void SetCurrentPage(
        ViewModelBase page,
        string title,
        string subtitle,
        string pageKey)
    {
        CurrentPageViewModel = page;

        CurrentPageTitle = title;
        CurrentPageSubtitle = subtitle;

        IsCatalogPage = pageKey == "Catalog";
        IsAppearancePage = pageKey == "Appearance";
        IsQrSettingsPage = pageKey == "Qr";
        IsGeneralSettingsPage = pageKey == "Settings";
    }
}
