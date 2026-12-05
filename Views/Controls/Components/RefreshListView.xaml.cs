using CommunityToolkit.WinUI;
using DependencyPropertyGenerator;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Views.Interfaces;

namespace Views.Controls.Components;

[DependencyProperty<string>("PersistedScrollPosition")]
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
    public object? RestoredScrollAnchor { get; set; } = null;
    public Func<object, string>? ItemToKeyHandler { get; set; } = null;

    private Window? window = null;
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
            ScrollToItem(items.First());
        }
    }

    public void ScrollToItem(object item) {
        ListView.ScrollIntoView(item, ScrollIntoViewAlignment.Leading);
    }

    // Must do two-step scroll.
    // If SetRelativeScrollPosition only:
    //     If called in constructor or loading, it may shift from the actual position.
    //     If called in loaded, it will cause a brief flash, and lose entry animation.
    // If call ScrollToItem:
    //     If called in loading, it will still shift.
    //     If called in loaded, it will still flash.
    private void ListView_LayoutUpdated(object? sender, object e) {
        ListView.LayoutUpdated -= ListView_LayoutUpdated;
        if (!string.IsNullOrWhiteSpace(PersistedScrollPosition) &&
            (RestoredScrollAnchor is not null)) {
            ScrollToItem(RestoredScrollAnchor);
        }
    }

    private void ListView_Loaded(object sender, RoutedEventArgs e) {
        if (!string.IsNullOrWhiteSpace(PersistedScrollPosition) &&
            (RestoredScrollAnchor is not null)) {
            SetRelativeScrollPosition(PersistedScrollPosition, _ => {
                PersistedScrollPosition = string.Empty;
                var anchor = RestoredScrollAnchor;
                RestoredScrollAnchor = null;
                return Task.FromResult(anchor).AsAsyncOperation();
            });
        }
        if ((window is null) &&
            (Application.Current is IWindowHelper windowHelper) &&
            windowHelper.TryGetWindow(this, out window)) {
            window.Closed += Window_Closed;
        }
        scrollViewer = ListView.FindDescendant<ScrollViewer>();
    }

    private void Window_Closed(object sender, WindowEventArgs args) {
        if (ItemToKeyHandler is not null) {
            PersistedScrollPosition = GetRelativeScrollPosition(new(ItemToKeyHandler));
        }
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
