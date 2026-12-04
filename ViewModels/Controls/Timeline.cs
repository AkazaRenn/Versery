using ViewModels.Abstractions;
using ViewModels.Shared;

namespace ViewModels.Controls;

public sealed partial class Timeline: PaginatedViewModel {
    public Account? Reblogger { get; } = null;
    public Status Content { get; }

    internal Timeline(Models.Entities.Timeline timeline, int version) : base(timeline.Id) {
        Content = Status.Create(timeline.Reblog ?? Id, version);
        if (timeline.Reblogger is not null) {
            Reblogger = Account.Create(timeline.Reblogger, version);
        }
    }

    public override void Update(int version) {
        Content.Update(version);
        Reblogger?.Update(version);
        if (Realized) {
            DownloadMedia();
        }
    }

    public override void DownloadMedia() {
        Content.DownloadMedia();
        Reblogger?.DownloadAvatar();
    }
}