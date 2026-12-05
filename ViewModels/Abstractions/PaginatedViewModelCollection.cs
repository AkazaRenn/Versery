using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Models;
using Models.Utilities;
using System.Collections.ObjectModel;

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

    public abstract string PersistedScrollPosition { get; set; }
    protected abstract Entity[] GetFromDatabase(uint count = itemsCountPerLoad, string? afterId = null);
    protected abstract Task<Page<Entity>> GetFromServer(uint count = itemsCountPerLoad, string? afterId = null);
    protected abstract ViewModel CreateViewModel(Entity entity, int version);
    protected readonly Client client = Models.Services.Get<Client>();

    private bool CanLoad => client.SignedIn && !IsLoading;
    private const uint itemsCountPerLoad = Constants.ItemsCountPerLoad;

    public PaginatedViewModelCollection() {
        StrongReferenceMessenger.Default.Register<Messages.SignInCompleted>(this);
        _ = LoadLatestItems();
    }

    public void Receive(Messages.SignInCompleted message) {
        ViewModels.Clear();
        _ = LoadLatestItems();
    }

    public Func<Task> LoadLatestItems => LoadLatestItemsInternal;
    private async Task LoadLatestItemsInternal() {
        await LoadMoreItems(0);
    }

    public string ViewModelToKeyHandler(object? obj) {
        return (obj as ViewModel)?.PaginateId ?? string.Empty;
    }

    public async void OnItemRealized(int index, bool realized, object? obj) {
        if (obj is ViewModel viewModel) {
            viewModel.Realized = realized;
        }

        if (realized) {
            if ((index == ViewModels.Count - 1) && MoreEntitiesToLoad) {
                await LoadMoreItems(ViewModels.Count);
            }
        }
    }

    private async Task LoadMoreItems(int startingIndex) {
        if (!CanLoad) {
            return;
        }

        IsLoading = true;
        int currentVersion = Version;

        try {
            var viewModelsPage = await LoadViewModels(startingIndex, currentVersion);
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
        } finally {
            IsLoading = false;
        }
    }

    private async Task<Page<ViewModel>> LoadViewModels(int startingIndex, int version) {
        string? afterId = null;

        // Load in UI thread for bootstrap load
        if (ViewModels.Count == 0) {
            var entities = GetFromDatabase(itemsCountPerLoad);
            if (entities.Length > 0) {
                return new([.. entities.Select(x => CreateViewModel(x, version))], true);
            }
        } else if (startingIndex == ViewModels.Count) {
            afterId = ViewModels[startingIndex - 1].PaginateId;
        }

        return await Task.Run(async () => {
            var page = await GetFromServer(itemsCountPerLoad, afterId);
            if ((page.Items.Length == 0) && (startingIndex > 0)) {
                var entities = GetFromDatabase(itemsCountPerLoad, afterId);
                page = new(entities, entities.Length >= itemsCountPerLoad);
            }
            return new Page<ViewModel>([.. page.Items.Select(x => CreateViewModel(x, version))], page.More);
        });
    }
}
