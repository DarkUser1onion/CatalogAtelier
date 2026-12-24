using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;

using QrCatalogGenerator.ViewModels;

namespace QrCatalogGenerator.Views;

/// Represents the main application window and handles catalog file selection,
/// export dialogs, and responsive navigation layout.
public partial class MainWindow : Window
{
    private MainWindowViewModel ViewModel =>
        (MainWindowViewModel)DataContext!;

    private bool _isCompactNavigation;

    /// Initializes the main window and registers layout update handlers.
    public MainWindow()
    {
        InitializeComponent();

        SizeChanged += (_, _) => UpdateNavigationLayout();

        Opened += (_, _) => UpdateNavigationLayout();
    }

    private void UpdateNavigationLayout()
    {
        var width = Bounds.Width;

        if (width <= 0)
            return;

        var compact = width < 1100;

        if (_isCompactNavigation == compact &&
            ShellGrid.ColumnDefinitions[0].Width.Value ==
            (compact ? 72 : 238))
        {
            return;
        }

        _isCompactNavigation = compact;

        ShellGrid.ColumnDefinitions[0].Width =
            new GridLength(compact ? 72 : 238);

        NavigationPanel.Padding = compact
            ? new Thickness(8, 20)
            : new Thickness(16, 22);

        BrandText.IsVisible = !compact;

        CatalogNavLabel.IsVisible = !compact;
        AppearanceNavLabel.IsVisible = !compact;
        QrNavLabel.IsVisible = !compact;
        GeneralNavLabel.IsVisible = !compact;
    }

    private async void OnImportClick(
        object? sender,
        RoutedEventArgs e)
    {
        var files = await StorageProvider.OpenFilePickerAsync(
            new FilePickerOpenOptions
            {
                Title = "Выберите Excel-файл",
                AllowMultiple = false,
                FileTypeFilter =
                [
                    new FilePickerFileType("Excel Workbook")
                    {
                        Patterns = ["*.xlsx"]
                    }
                ]
            });

        if (files.Count == 0)
            return;

        var filePath = files[0].Path.LocalPath;

        if (string.IsNullOrWhiteSpace(filePath))
            return;

        await ViewModel.ImportAsync(filePath);
    }

    private async void OnExportClick(
        object? sender,
        RoutedEventArgs e)
    {
        if (!ViewModel.CanExport)
            return;

        var file = await StorageProvider.SaveFilePickerAsync(
            new FilePickerSaveOptions
            {
                Title = "Сохранить каталог с QR-кодами",
                SuggestedFileName = "catalog_with_qr.xlsx",
                FileTypeChoices =
                [
                    new FilePickerFileType("Excel Workbook")
                    {
                        Patterns = ["*.xlsx"]
                    }
                ]
            });

        if (file is null)
            return;

        var outputPath = file.Path.LocalPath;

        if (string.IsNullOrWhiteSpace(outputPath))
            return;

        if (string.IsNullOrEmpty(Path.GetExtension(outputPath)))
            outputPath += ".xlsx";

        await ViewModel.ExportAsync(outputPath);
    }
}