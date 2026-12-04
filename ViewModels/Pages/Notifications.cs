using Models;
using ViewModels.Abstractions;
using ViewModels.Controls;

namespace ViewModels.Pages;

public sealed partial class Notifications: PaginatedViewModelCollection<Notification, Models.Entities.Notification> {
    protected override Notification CreateViewModel(Models.Entities.Notification entity, int version) {
        return new(entity, version);
    }

    protected override Page<Models.Entities.Notification> GetFromDatabase(uint count, string? afterId = null) {
        return client.GetNotification(count, afterId);
    }

    protected override async Task<Page<Models.Entities.Notification>> GetFromServer(uint count, string? afterId = null) {
        return await client.GetNotificationFromServer(count, afterId);
    }
}
