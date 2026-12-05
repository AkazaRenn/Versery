using Microsoft.UI.Xaml;
using System.Diagnostics.CodeAnalysis;

namespace Views.Interfaces;

public interface IWindowHelper {
    public T CreateWindow<T>() where T : Window, new();

    public bool TryGetWindow(UIElement element, [NotNullWhen(true)] out Window? window);
}
