using System.Diagnostics.CodeAnalysis;

using Avalonia.Controls;
using Avalonia.Controls.Templates;

using QrCatalogGenerator.ViewModels;

namespace QrCatalogGenerator;

[RequiresUnreferencedCode(
    "ViewLocator uses reflection to resolve views.")]
public sealed class ViewLocator : IDataTemplate
{
    private const string CatalogView =
        "QrCatalogGenerator.Views.Pages.CatalogPageView";

    public Control? Build(object? param)
    {
        if (param is null)
            return null;

        var viewName = param is MainWindowViewModel
            ? CatalogView
            : param.GetType().FullName?
                .Replace(
                    "ViewModel",
                    "View",
                    StringComparison.Ordinal);

        if (string.IsNullOrWhiteSpace(viewName))
            return CreateError("Не удалось определить имя страницы.");

        var viewType = typeof(ViewLocator)
            .Assembly
            .GetType(viewName);

        if (viewType is null)
            return CreateError($"Страница не найдена: {viewName}");

        if (Activator.CreateInstance(viewType) is Control view)
            return view;

        return CreateError($"Не удалось создать страницу: {viewName}");
    }

    private static Control CreateError(string message)
    {
        return new TextBlock
        {
            Text = message,
            TextWrapping = Avalonia.Media.TextWrapping.Wrap,
            Margin = new Avalonia.Thickness(20)
        };
    }

    public bool Match(object? data)
    {
        return data is ViewModelBase;
    }
}