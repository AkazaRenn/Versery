using ViewModels.Abstractions;
using ViewModels.Controls;
using ViewModels.Interfaces;

namespace ViewModels.Pages;

public sealed partial class Notifications: PaginatedViewModelCollection<Notification, Models.Entities.Notification>, IPage {
    public bool CanPost => true;

    public override string PersistedScrollPosition {
        get => client.ScrollPosition?.NotificationsBase64 ?? string.Empty;
        set => client.ScrollPosition?.NotificationsBase64 = value;
    }

    protected override string PersistedScrollAnchorId {
        get => client.ScrollPosition?.NotificationsAnchorId ?? string.Empty;
        set => client.ScrollPosition?.NotificationsAnchorId = value;
    }

    protected override Notification CreateViewModel(Models.Entities.Notification entity, int version) {
        return new(entity, version);
    }

    protected override Models.Entities.Page<Models.Entities.Notification> GetFromDatabase(string? id, uint afterCount, uint beforeCount) {
        return client.GetNotification(id, afterCount, beforeCount);
    }

    protected override async Task<Models.Entities.Page<Models.Entities.Notification>> GetFromServer(uint count, string? afterId) {
        return await client.GetNotificationFromServer(count, afterId);
    }
}
