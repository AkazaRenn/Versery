using ViewModels.Abstractions;
using ViewModels.Shared;

namespace ViewModels.Controls;

public sealed partial class Notification: PaginatedViewModel {
    public override string PaginateId => Group.PageMinId ?? Id;
    public NotificationGroup Group { get; }

    internal Notification(Models.Entities.Notification notification, int version) : base(notification.Id) {
        Group = NotificationGroup.Create(notification.GroupKey, version);
    }

    public override void Update(int version) {
        Group.Update(version);
        if (Realized) {
            DownloadMedia();
        }
    }

    public override void DownloadMedia() {
        Group.DownloadMedia();
    }
}