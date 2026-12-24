using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;

using QrCatalogGenerator.ViewModels;

namespace QrCatalogGenerator.Views;

public partial class MainWindow : Window
{
    private MainWindowViewModel ViewModel =>
        (MainWindowViewModel)DataContext!;

    private enum LayoutMode
    {
        Compact,
        Medium,
        Wide
    }

    private LayoutMode? _currentLayoutMode;

    private const double CompactBreakpoint = 1000;
    private const double WideBreakpoint = 1200;

    public MainWindow()
    {
        InitializeComponent();

        Opened += (_, _) => UpdateResponsiveLayout();

        SizeChanged += (_, _) => UpdateResponsiveLayout();
    }

    private void UpdateResponsiveLayout()
    {
        var width = Bounds.Width;
        var height = Bounds.Height;

        if (width <= 0 || height <= 0)
            return;

        var mode = width < CompactBreakpoint
            ? LayoutMode.Compact
            : width < WideBreakpoint
                ? LayoutMode.Medium
                : LayoutMode.Wide;

        if (_currentLayoutMode != mode)
        {
            _currentLayoutMode = mode;
            ApplyLayoutMode(mode);
        }

        UpdateWorkspaceHeight(mode, height);
    }

    private void ApplyLayoutMode(LayoutMode mode)
    {
        WorkspaceGrid.ColumnDefinitions.Clear();
        WorkspaceGrid.RowDefinitions.Clear();

        if (mode == LayoutMode.Compact)
        {
            // One column, two vertically stacked panels.

            WorkspaceGrid.ColumnDefinitions.Add(
                new ColumnDefinition
                {
                    Width = new GridLength(
                        1,
                        GridUnitType.Star)
                });

            WorkspaceGrid.RowDefinitions.Add(
                new RowDefinition
                {
                    Height = GridLength.Auto
                });

            WorkspaceGrid.RowDefinitions.Add(
                new RowDefinition
                {
                    Height = GridLength.Auto
                });

            Grid.SetColumn(CatalogPanel, 0);
            Grid.SetRow(CatalogPanel, 0);

            Grid.SetColumn(InspectorPanel, 0);
            Grid.SetRow(InspectorPanel, 1);

            WorkspaceGrid.ColumnSpacing = 0;
            WorkspaceGrid.RowSpacing = 18;

            CatalogPanel.Height = 420;
            InspectorPanel.Height = 560;
        }
        else
        {
            // Two columns.

            var catalogWeight =
                mode == LayoutMode.Medium ? 1.55 : 1.85;

            WorkspaceGrid.ColumnDefinitions.Add(
                new ColumnDefinition
                {
                    Width = new GridLength(
                        catalogWeight,
                        GridUnitType.Star)
                });

            WorkspaceGrid.ColumnDefinitions.Add(
                new ColumnDefinition
                {
                    Width = new GridLength(
                        1,
                        GridUnitType.Star)
                });

            WorkspaceGrid.RowDefinitions.Add(
                new RowDefinition
                {
                    Height = new GridLength(
                        1,
                        GridUnitType.Star)
                });

            Grid.SetColumn(CatalogPanel, 0);
            Grid.SetRow(CatalogPanel, 0);

            Grid.SetColumn(InspectorPanel, 1);
            Grid.SetRow(InspectorPanel, 0);

            WorkspaceGrid.ColumnSpacing = 18;
            WorkspaceGrid.RowSpacing = 0;

            CatalogPanel.Height = double.NaN;
            InspectorPanel.Height = double.NaN;
        }
    }

    private void UpdateWorkspaceHeight(
        LayoutMode mode,
        double windowHeight)
    {
        if (mode == LayoutMode.Compact)
        {
            // Content height exceeds the viewport.
            // ScrollViewer provides vertical navigation.
            WorkspaceGrid.Height = 1000;
        }
        else
        {
            var viewportHeight = WorkspaceScrollViewer.Bounds.Height;

            if (viewportHeight <= 0)
                viewportHeight = windowHeight - 300;

            WorkspaceGrid.Height = Math.Max(
                420,
                viewportHeight);
        }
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