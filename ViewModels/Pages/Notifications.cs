using Models;
using Models.DataPersistence;
using ViewModels.Abstractions;
using ViewModels.Controls;

namespace ViewModels.Pages;

public sealed partial class Notifications: PaginatedViewModelCollection<Notification, Models.Entities.Notification> {
    private readonly Settings settings = Services.Get<Settings>();

    public override string PersistedScrollPosition {
        get => settings.NotificationsScrollPosition;
        set => settings.NotificationsScrollPosition = value;
    }
    protected override string PersistedScrollAnchorId {
        get => settings.NotificationsScrollAnchorId;
        set => settings.NotificationsScrollAnchorId = value;
    }

    protected override Notification CreateViewModel(Models.Entities.Notification entity, int version) {
        return new(entity, version);
    }

    protected override Models.Entities.Notification[] GetFromDatabase(
        uint count,
        string? afterId = null,
        string? beforeId = null,
        string? aroundId = null) {
        return client.GetNotification(count, afterId);
    }

    protected override async Task<Page<Models.Entities.Notification>> GetFromServer(
        uint count,
        string? afterId = null,
        string? beforeId = null) {
        return await client.GetNotificationFromServer(count, afterId);
    }
}
