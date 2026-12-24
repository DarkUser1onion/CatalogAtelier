using Avalonia;
using Avalonia.Controls;

namespace QrCatalogGenerator.Views.Pages;

/// Represents the catalog page with the product list, QR preview,
/// and responsive workspace layout.
public partial class CatalogPageView : UserControl
{
    private enum LayoutMode
    {
        Compact,
        Wide
    }

    private const double CompactThreshold = 1130;
    private const double WideThreshold = 1170;

    private LayoutMode? _currentMode;
    private WindowBase? _hostWindow;

    /// Initializes the catalog page and registers window lifecycle handlers.
    public CatalogPageView()
    {
        InitializeComponent();

        Loaded += (_, _) => AttachToWindow();
        Unloaded += (_, _) => DetachFromWindow();
    }

    private void AttachToWindow()
    {
        if (_hostWindow is not null)
            return;

        _hostWindow = TopLevel.GetTopLevel(this) as WindowBase;

        if (_hostWindow is null)
            return;

        _hostWindow.Resized += OnHostWindowResized;

        UpdateLayoutMode(_hostWindow.ClientSize.Width);
    }

    private void DetachFromWindow()
    {
        if (_hostWindow is null)
            return;

        _hostWindow.Resized -= OnHostWindowResized;
        _hostWindow = null;
    }

    private void OnHostWindowResized(
        object? sender,
        WindowResizedEventArgs e)
    {
        UpdateLayoutMode(e.ClientSize.Width);
    }

    private void UpdateLayoutMode(double width)
    {
        if (width <= 0)
            return;

        LayoutMode mode;

        if (_currentMode is null)
        {
            mode = width < 1150
                ? LayoutMode.Compact
                : LayoutMode.Wide;
        }
        else if (_currentMode == LayoutMode.Wide)
        {
            mode = width <= CompactThreshold
                ? LayoutMode.Compact
                : LayoutMode.Wide;
        }
        else
        {
            mode = width >= WideThreshold
                ? LayoutMode.Wide
                : LayoutMode.Compact;
        }

        if (_currentMode == mode)
            return;

        _currentMode = mode;
        ApplyLayout(mode);
    }

    private void ApplyLayout(LayoutMode mode)
    {
        WorkspaceGrid.ColumnDefinitions.Clear();
        WorkspaceGrid.RowDefinitions.Clear();

        if (mode == LayoutMode.Compact)
        {
            WorkspaceGrid.ColumnDefinitions.Add(
                new ColumnDefinition(GridLength.Star));

            WorkspaceGrid.RowDefinitions.Add(
                new RowDefinition(GridLength.Auto));

            WorkspaceGrid.RowDefinitions.Add(
                new RowDefinition(GridLength.Auto));

            Grid.SetColumn(CatalogPanel, 0);
            Grid.SetRow(CatalogPanel, 0);

            Grid.SetColumn(InspectorPanel, 0);
            Grid.SetRow(InspectorPanel, 1);

            WorkspaceGrid.ColumnSpacing = 0;
            WorkspaceGrid.RowSpacing = 18;

            WorkspaceGrid.Height = 1050;
            CatalogPanel.Height = 430;
            InspectorPanel.Height = 590;
        }
        else
        {
            WorkspaceGrid.ColumnDefinitions.Add(
                new ColumnDefinition(
                    new GridLength(1.85, GridUnitType.Star)));

            WorkspaceGrid.ColumnDefinitions.Add(
                new ColumnDefinition(GridLength.Star));

            WorkspaceGrid.RowDefinitions.Add(
                new RowDefinition(GridLength.Star));

            Grid.SetColumn(CatalogPanel, 0);
            Grid.SetColumn(InspectorPanel, 1);

            Grid.SetRow(CatalogPanel, 0);
            Grid.SetRow(InspectorPanel, 0);

            WorkspaceGrid.ColumnSpacing = 18;
            WorkspaceGrid.RowSpacing = 0;

            WorkspaceGrid.Height = double.NaN;
            CatalogPanel.Height = double.NaN;
            InspectorPanel.Height = double.NaN;
        }
    }
}
