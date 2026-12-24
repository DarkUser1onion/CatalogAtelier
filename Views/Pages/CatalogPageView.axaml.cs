using Avalonia;
using Avalonia.Controls;

namespace QrCatalogGenerator.Views.Pages;

public partial class CatalogPageView : UserControl
{
    private enum LayoutMode
    {
        Compact,
        Wide
    }

    private LayoutMode? _currentMode;

    public CatalogPageView()
    {
        InitializeComponent();

        SizeChanged += (_, e) =>
        {
            UpdateLayoutMode(e.NewSize.Width, e.NewSize.Height);
        };

        AttachedToVisualTree += (_, _) =>
        {
            UpdateLayoutMode(Bounds.Width, Bounds.Height);
        };
    }

    private void OnSizeChanged(
        object? sender,
        SizeChangedEventArgs e)
    {
        UpdateLayoutMode(
            e.NewSize.Width,
            e.NewSize.Height);
    }

    private void UpdateLayoutMode(
        double width,
        double height)
    {
        if (width <= 0 || height <= 0)
            return;

        var mode = width < 900
            ? LayoutMode.Compact
            : LayoutMode.Wide;

        if (_currentMode != mode)
        {
            _currentMode = mode;
            ApplyLayout(mode);
        }

        if (mode == LayoutMode.Compact)
        {
            WorkspaceGrid.Height = 1050;
            CatalogPanel.Height = 430;
            InspectorPanel.Height = 590;
        }
        else
        {
            WorkspaceGrid.Height = double.NaN;
            CatalogPanel.Height = double.NaN;
            InspectorPanel.Height = double.NaN;
        }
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
        }
    }
}