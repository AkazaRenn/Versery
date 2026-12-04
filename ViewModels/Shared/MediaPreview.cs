using CommunityToolkit.Mvvm.ComponentModel;
using Models.DataPersistence;

namespace ViewModels.Shared;

public sealed partial class MediaPreview: ObservableObject {
    public Uri? Full { get; private set; } = null;
    public Uri? Remote { get; private set; } = null;

    [ObservableProperty]
    public partial double Aspect { get; private set; } = 1;
    [ObservableProperty]
    public partial string? Blurhash { get; private set; } = null;
    [ObservableProperty]
    public partial string? Description { get; private set; } = null;
    [ObservableProperty]
    public partial Uri? Uri { get; private set; } = null;

    public MediaPreview(Models.Server.Entities.MediaAttachment media) {
        Apply(media);
    }

    internal void Apply(Models.Server.Entities.MediaAttachment media) {
        Aspect = media.Meta?.Original?.Aspect ?? 1;
        Blurhash = media.Blurhash;
        Description = media.Description;
        Full = media.RemoteUrl;
        if (Remote != media.PreviewUrl) {
            Remote = media.PreviewUrl;
            Uri = null;
        }
    }

    internal async void Download() {
        var remote = Remote;
        if (Uri is null && remote is not null) {
            var uri = await Cache.Get(remote);
            if (Remote == remote) {
                Uri = uri;
            }
        }
    }
}
