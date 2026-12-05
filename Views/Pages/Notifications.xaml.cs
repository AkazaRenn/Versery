using Microsoft.UI.Xaml.Controls;
using Views.Interfaces;

namespace Views.Pages;

internal sealed partial class Notifications: Page, INavigationPage {
    private readonly ViewModels.Pages.Notifications viewModel = new();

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
}
