using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Models.DataPersistence;

namespace ViewModels.Shared;

public sealed partial class PreviewCard: ObservableObject {
    [ObservableProperty]
    public partial Uri? Url { get; private set; } = null;
    [ObservableProperty]
    public partial string Title { get; private set; } = string.Empty;
    [ObservableProperty]
    public partial string Description { get; private set; } = string.Empty;
    [ObservableProperty]
    public partial string ProviderName { get; private set; } = string.Empty;
    [ObservableProperty]
    public partial Uri? ImageRemote { get; private set; } = null;
    [ObservableProperty]
    public partial Uri? Image { get; private set; } = null;

    [RelayCommand]
    private void Invoke() {
        if (Url is not null) {
            _ = Windows.System.Launcher.LaunchUriAsync(Url);
        }
    }

    public PreviewCard(Models.Server.Entities.PreviewCard card) {
        Apply(card);
    }

    internal void Apply(Models.Server.Entities.PreviewCard card) {
        Url = card.Url;
        Title = card.Title;
        Description = card.Description;
        ProviderName = card.ProviderName;
        if (ImageRemote != card.Image) {
            ImageRemote = card.Image;
            Image = null;
        }
    }

    internal async void DownloadImage() {
        var remote = ImageRemote;
        if (Image is null && remote is not null) {
            var image = await Cache.Get(remote);
            if (ImageRemote == remote) {
                Image = image;
            }
        }
    }
}
