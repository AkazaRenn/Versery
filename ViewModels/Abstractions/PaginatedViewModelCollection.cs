using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Models;
using Models.Utilities;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;

namespace ViewModels.Abstractions;

public abstract partial class PaginatedViewModelCollection: ObservableObject {
    private static int version = 0;
    protected static int Version => ++version;

    [ObservableProperty]
    public partial bool IsLoading { get; protected set; } = false;
    [ObservableProperty]
    public partial bool MoreEntitiesToLoad { get; protected set; } = true;
}


public abstract class PaginatedViewModelCollection<ViewModel, Entity>: PaginatedViewModelCollection, IRecipient<Messages.SignInCompleted>
    where ViewModel : PaginatedViewModel
    where Entity : Models.Interfaces.IDatabaseEntity {
    public ObservableCollection<ViewModel> ViewModels { get; } = [];
    private readonly AsyncLock loadLock = new();

    public abstract string PersistedScrollPosition { get; set; }
    protected abstract string PersistedScrollAnchorId { get; set; }
    protected abstract Entity[] GetFromDatabase(string? id = null, uint afterCount = 0, uint beforeCount = 0);
    protected abstract Task<Page<Entity>> GetFromServer(uint count = itemsCountPerLoad, string? afterId = null, string? beforeId = null);
    protected abstract ViewModel CreateViewModel(Entity entity, int version);
    protected readonly Client client = Models.Services.Get<Client>();

    private const uint itemsCountPerLoad = 40;
    private const uint bootstrapLoadItemsCount = 20;

    public PaginatedViewModelCollection() {
        loadLock.StateChanged += isLocked => IsLoading = isLocked;
        LoadInitialItems();
        FillRemainingItems();
        StrongReferenceMessenger.Default.Register<Messages.SignInCompleted>(this);
    }

    public void Receive(Messages.SignInCompleted message) {
        ViewModels.Clear();
        _ = LoadLatestItems();
    }

    public Func<Task> LoadLatestItems => () => LoadMoreItems(true);

    public string ViewModelToKeyHandler(object? obj) {
        var key = (obj as ViewModel)?.PaginateId ?? string.Empty;
        PersistedScrollAnchorId = key;
        return key;
    }

    public IAsyncOperation<object?> KeyToViewModelHandler(string _) {
        return Task.FromResult<object?>(PersistedScrollAnchor).AsAsyncOperation();
    }

    public ViewModel? PersistedScrollAnchor {
        get {
            if (string.IsNullOrWhiteSpace(PersistedScrollAnchorId)) {
                return null;
            }
            return ViewModels.FirstOrDefault(viewModel => viewModel.PaginateId == PersistedScrollAnchorId);
        }
    }

    public async void OnItemRealized(int index, bool realized, object? obj) {
        if (obj is ViewModel viewModel) {
            viewModel.Realized = realized;
        }

        if (realized) {
            if ((index == ViewModels.Count - 1) && MoreEntitiesToLoad) {
                await LoadMoreItems(false);
            }
        }
    }

    private async Task LoadMoreItems(bool refresh = true) {
        using var _ = await loadLock.Lock();
        if (!client.SignedIn) {
            return;
        }

        int startingIndex = refresh ? 0 : ViewModels.Count;
        int currentVersion = Version;
        var viewModelsPage = await Task.Run(() => LoadViewModels(startingIndex, currentVersion));
        MoreEntitiesToLoad = viewModelsPage.More;
        var viewModels = viewModelsPage.Items;
        if (viewModels.Length == 0) {
            return;
        }

        int overlappingStartingIndex;
        if (startingIndex == ViewModels.Count) {
            overlappingStartingIndex = -1;
        } else {
            overlappingStartingIndex = Array.FindIndex(viewModels, x => x.Id == ViewModels[startingIndex].Id);
        }
        if (overlappingStartingIndex < 0) {
            overlappingStartingIndex = viewModels.Length;
            if (startingIndex == 0) {
                ViewModels.Clear();
            }
        }

        // Reduce the size of the collection to match the new items
        for (int i = ViewModels.Count - 1; i >= viewModels.Length + startingIndex; i--) {
            ViewModels.RemoveAt(i);
        }

        // Add new items to the beginning
        for (int i = 0; i < overlappingStartingIndex; i++) {
            int targetIndex = i + startingIndex;
            ViewModels.Insert(i + startingIndex, viewModels[i]);
            ViewModels[targetIndex].Update(currentVersion);
        }

        // Update existing items and remove any that is no longer present
        for (int i = overlappingStartingIndex; i < viewModels.Length;) {
            int targetIndex = i + startingIndex;
            // Getting extra item from sever response
            // Rare case, just remove all of the rest and re-add
            if (targetIndex >= ViewModels.Count) {
                for (int j = i; j < viewModels.Length; j++) {
                    ViewModels.Add(viewModels[j]);
                    viewModels[j].Update(currentVersion);
                }
                break;
            }
            if (viewModels[i].Id == ViewModels[targetIndex].Id) {
                ViewModels[targetIndex].Update(currentVersion);
                i++;
            } else {
                ViewModels.RemoveAt(targetIndex);
            }
        }

        // Clear the rest of the items
        for (int i = ViewModels.Count - 1; i >= viewModels.Length + startingIndex; i--) {
            ViewModels.RemoveAt(i);
        }
    }

    private async Task<Page<ViewModel>> LoadViewModels(int startingIndex, int version) {
        string? afterId = null;
        if ((startingIndex > 0) && (startingIndex == ViewModels.Count)) {
            afterId = ViewModels[startingIndex - 1].PaginateId;
        }

        var page = await GetFromServer(itemsCountPerLoad, afterId: afterId);
        if ((page.Items.Length == 0) && (startingIndex > 0)) {
            var entities = GetFromDatabase(afterId, itemsCountPerLoad);
            page = new(entities, entities.Length >= itemsCountPerLoad);
        }
        return new Page<ViewModel>([.. page.Items.Select(x => CreateViewModel(x, version))], page.More);
    }

    private void LoadInitialItems() {
        if (!client.SignedIn) {
            return;
        }

        int currentVersion = Version;
        var anchorId = string.IsNullOrWhiteSpace(PersistedScrollAnchorId) ? null : PersistedScrollAnchorId;
        var afterCount = anchorId is null ? bootstrapLoadItemsCount : bootstrapLoadItemsCount / 2;
        var entities = GetFromDatabase(anchorId, afterCount, bootstrapLoadItemsCount - afterCount);
        var viewModels = entities.Select(entity => CreateViewModel(entity, currentVersion)).ToArray();
        foreach (var viewModel in viewModels) {
            ViewModels.Add(viewModel);
            viewModel.Update(currentVersion);
        }
    }

    private async void FillRemainingItems() {
        using var _ = await loadLock.Lock();
        await Task.Delay(2000);
        if (!client.SignedIn || ViewModels.Count == 0) {
            return;
        }

        int currentVersion = Version;
        var previous = await Task.Run(() => {
            var entities = GetFromDatabase(ViewModels[0].PaginateId, beforeCount: int.MaxValue);
            return entities.Reverse().Select(entity => CreateViewModel(entity, currentVersion)).ToArray();
        });
        for (var i = 0; i < previous.Length; i++) {
            ViewModels.Insert(i, previous[i]);
            previous[i].Update(currentVersion);
        }
    }
}
