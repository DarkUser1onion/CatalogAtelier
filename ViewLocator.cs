using System.Diagnostics.CodeAnalysis;

using Avalonia.Controls;
using Avalonia.Controls.Templates;

using QrCatalogGenerator.ViewModels;

namespace QrCatalogGenerator;

/// Resolves page views from view model types using reflection
/// and the application's view naming convention.
[RequiresUnreferencedCode(
    "ViewLocator uses reflection to resolve views.")]
public sealed class ViewLocator : IDataTemplate
{
    private const string CatalogView =
        "QrCatalogGenerator.Views.Pages.CatalogPageView";

    /// Creates a view corresponding to the supplied view model.
    /// <param name="param">View model used to determine the view type.</param>
    /// <returns>The created control, an error text control, or null when the parameter is null.</returns>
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

    /// Determines whether the supplied object is an application view model.
    /// <param name="data">Object to evaluate.</param>
    /// <returns>True when the object is a ViewModelBase instance; otherwise, false.</returns>
    public bool Match(object? data)
    {
        return data is ViewModelBase;
    }
}