using System.Diagnostics.CodeAnalysis;

using Avalonia.Controls;
using Avalonia.Controls.Templates;

using QrCatalogGenerator.ViewModels;

namespace QrCatalogGenerator;

[RequiresUnreferencedCode(
    "ViewLocator uses reflection to resolve views.")]
public class ViewLocator : IDataTemplate
{
    private const string CatalogViewName =
        "QrCatalogGenerator.Views.Pages.CatalogPageView";

    public Control? Build(object? param)
    {
        if (param is null)
            return null;

        var viewName = param is MainWindowViewModel
            ? CatalogViewName
            : param.GetType()
                .FullName?
                .Replace(
                    "ViewModel",
                    "View",
                    StringComparison.Ordinal);

        if (string.IsNullOrWhiteSpace(viewName))
        {
            return new TextBlock
            {
                Text = "Unable to resolve view."
            };
        }

        var viewType = typeof(ViewLocator)
            .Assembly
            .GetType(viewName);

        if (viewType is null)
        {
            return new TextBlock
            {
                Text = $"View not found: {viewName}"
            };
        }

        if (Activator.CreateInstance(viewType) is Control view)
            return view;

        return new TextBlock
        {
            Text = $"Unable to create view: {viewName}"
        };
    }

    public bool Match(object? data)
    {
        return data is ViewModelBase;
    }
}