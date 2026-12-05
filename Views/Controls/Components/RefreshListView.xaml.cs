using CommunityToolkit.WinUI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace Views.Controls.Components;

internal sealed partial class RefreshListView: RefreshContainer {
    public object ItemsSource { set => ListView.ItemsSource = value; }
    public DataTemplate ItemTemplate { set => ListView.ItemTemplate = value; }
    public Func<Task>? LoadLatest { get; set; } = null;
    public event Action<int, bool, object?>? OnItemRealized;
    public bool IsLoading {
        get => !LoadMoreButton.IsEnabled;
        set => LoadMoreButton.IsEnabled = !value;
    }
    public Visibility LoadMoreButtonVisibility {
        get => LoadMoreButton.Visibility;
        set => LoadMoreButton.Visibility = value;
    }

    private ScrollViewer? scrollViewer = null;
    public bool IsOnTop => scrollViewer?.VerticalOffset == 0;

    public void ScrollToTop() {
        if ((ListView.ContainerFromIndex(0) is not null) &&
            (ListView.ContainerFromIndex(1) is not null)) {
            scrollViewer?.ChangeView(null, 0, null, false);
        } else {
            ScrollToTopItem();
        }
    }

    public string GetRelativeScrollPosition(ListViewItemToKeyHandler itemToKeyHandler) {
        return ListViewPersistenceHelper.GetRelativeScrollPosition(ListView, itemToKeyHandler);
    }

    public void SetRelativeScrollPosition(string relativeScrollPosition, ListViewKeyToItemHandler keyToItemHandler) {
        _ = ListViewPersistenceHelper.SetRelativeScrollPositionAsync(
            ListView,
            relativeScrollPosition,
            keyToItemHandler);
    }

    private void ScrollToTopItem() {
        if ((ListView.ItemsSource is IEnumerable<object> items) &&
            items.Any()) {
            ScrollToViewModel(items.First());
        }
    }

    public void ScrollToViewModel(object viewModel) {
        ListView.ScrollIntoView(viewModel, ScrollIntoViewAlignment.Leading);
    }

    private void ListView_Loaded(object sender, RoutedEventArgs e) {
        scrollViewer = ListView.FindDescendant<ScrollViewer>();
    }

    private async void RefreshListView_RefreshRequested(RefreshContainer sender, RefreshRequestedEventArgs args) {
        if (LoadLatest is null) {
            return;
        }

        var deferral = args.GetDeferral();
        await LoadLatest();
        deferral.Complete();
    }

    private void ListView_ContainerContentChanging(ListViewBase sender, ContainerContentChangingEventArgs args) {
        if (args.InRecycleQueue) {
            OnItemRealized?.Invoke(args.ItemIndex, false, args.Item);
        } else if (args.Phase == 0) {
            OnItemRealized?.Invoke(args.ItemIndex, true, args.Item);
        }
    }

    public RefreshListView() {
        InitializeComponent();
    }
}
