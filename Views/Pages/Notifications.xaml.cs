using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using ViewModels.Abstractions;
using Views.Interfaces;

namespace Views.Pages;

internal sealed partial class Notifications: Page, INavigationPage {
    private readonly ViewModels.Pages.Notifications viewModel = new();
    private Window? window = null;

    public Notifications() {
        InitializeComponent();
    }

    public static Type Type => typeof(Notifications);

    public async Task OnNavigationReInvoke() {
        if (RefreshListView.IsOnTop) {
            RefreshListView.RequestRefresh();
        } else {
            RefreshListView.ScrollToTop();
        }
    }

    private void RefreshListView_OnItemRealized(int index, bool realized, object? obj) {
        viewModel.OnItemRealized(index, realized, obj);
    }

    private void Page_Loaded(object sender, RoutedEventArgs e) {
        if ((window is null) && (Application.Current is IWindowHelper windowHelper)) {
            windowHelper.TryGetWindow(this, out window);
            window?.Closed += Window_Closed;
        }
    }

    private void Window_Closed(object sender, WindowEventArgs args) {
        viewModel.PersistedScrollPosition = RefreshListView.GetRelativeScrollPosition(viewModel.ViewModelToKeyHandler);
    }
}
