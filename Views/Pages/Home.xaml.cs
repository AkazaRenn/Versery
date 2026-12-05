using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Views.Interfaces;

namespace Views.Pages;

internal sealed partial class Home: Page, INavigationPage {
    private readonly ViewModels.Pages.Home viewModel = new();
    private Window? window = null;

    public Home() {
        InitializeComponent();
    }

    public static Type Type => typeof(Home);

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

    private void Page_LayoutUpdated(object? sender, object args) {
        LayoutUpdated -= Page_LayoutUpdated;
        if (viewModel.PersistedScrollAnchor is { } anchor) {
            RefreshListView.ScrollToViewModel(anchor);
        }
    }

    private void Page_Loaded(object sender, RoutedEventArgs e) {
        if (!string.IsNullOrWhiteSpace(viewModel.PersistedScrollPosition)) {
            RefreshListView.SetRelativeScrollPosition(viewModel.PersistedScrollPosition, viewModel.KeyToViewModelHandler);
        }
        if ((window is null) && (Application.Current is IWindowHelper windowHelper)) {
            windowHelper.TryGetWindow(this, out window);
            window?.Closed += Window_Closed;
        }
    }

    private void Window_Closed(object sender, WindowEventArgs args) {
        viewModel.PersistedScrollPosition = RefreshListView.GetRelativeScrollPosition(viewModel.ViewModelToKeyHandler);
    }
}
