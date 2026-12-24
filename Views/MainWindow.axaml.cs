using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using QrCatalogGenerator.ViewModels;

namespace QrCatalogGenerator.Views;

public partial class MainWindow : Window
{
    private MainWindowViewModel ViewModel =>
        (MainWindowViewModel)DataContext!;

    public MainWindow()
    {
        InitializeComponent();
    }

    public async void OnImportClick(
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

    public async void OnExportClick(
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