using Model.Database.EntityStores;
using Model.Database.PaginatedEntityStores;
using Model.Utilities;

namespace Model;

public sealed partial class Client {
    private Database database = null!;

    public Entities.Timeline[] GetTimelineFromDatabase(uint count, string? afterId = null) {
        return database.GetTimeline(count, afterId);
    }

    public Entities.Notification[] GetNotificationFromDatabase(uint count, string? afterId = null) {
        return database.GetNotification(count, afterId);
    }

    public Entities.Status? GetStatus(string id) {
        return database.GetStatus(id);
    }

    public Entities.Account? GetAccount(string id) {
        return database.GetAccount(id);
    }

    public Entities.NotificationGroup? GetNotificationGroup(string id) {
        return database.GetNotificationGroup(id);
    }

    private sealed class Database(string account): IDisposable {
        private Timeline? timeline = new(account);
        private Timeline Timeline => timeline ?? throw new ObjectDisposedException(nameof(Database));
        private Notification? notification = new(account);
        private Notification Notification => notification ?? throw new ObjectDisposedException(nameof(Database));
        private NotificationGroup? notificationGroup = new(account);
        private NotificationGroup NotificationGroup => notificationGroup ?? throw new ObjectDisposedException(nameof(Database));
        private Status? status = new(account);
        private Status Status => status ?? throw new ObjectDisposedException(nameof(Database));
        private Account? accountEntity = new(account);
        private Account Account => accountEntity ?? throw new ObjectDisposedException(nameof(Database));

        public Entities.Timeline[] GetTimeline(uint count, string? afterId = null) {
            return [.. Timeline.Get(count, afterId)];
        }

        public Entities.Timeline[] AddTimeline(IEnumerable<Model.Server.Entities.Status> serverStatuses, string? afterId = null) {
            serverStatuses = serverStatuses.ToCollection();
            var flattened = serverStatuses.Flattened.DistinctBy(x => x.Id).ToCollection();
            Status.Add(flattened.Select(x => new Entities.Status(x)));
            var accounts = flattened.DistinctBy(x => x.Account.Id).Select(x => new Entities.Account(x.Account));
            Account.Add(accounts);

            var dbTimelines = serverStatuses.Select(x => new Entities.Timeline(x)).ToArray();
            Timeline.Add(dbTimelines, afterId is null);
            return dbTimelines;
        }

        public Entities.Notification[] GetNotification(uint count, string? afterId = null) {
            return [.. Notification.Get(count, afterId)];
        }

        public Entities.Notification[] AddNotification(Model.Server.Entities.GroupedNotificationsResults notifications, string? afterId = null) {
            var flattened = notifications.Statuses.Flattened.DistinctBy(x => x.Id).ToCollection();
            Status.Add(flattened.Select(x => new Entities.Status(x)));
            var accounts = notifications.Accounts.Concat(flattened.Select(x => x.Account)).DistinctBy(x => x.Id).Select(x => new Entities.Account(x));
            Account.Add(accounts);

            NotificationGroup.Add(notifications.NotificationGroups.Select(x => new Entities.NotificationGroup(x)));

            var dbNotifications = notifications.NotificationGroups.Select(x => new Entities.Notification(x)).ToArray();
            Notification.Add(dbNotifications, afterId is null);
            return dbNotifications;
        }

        public Entities.Status? GetStatus(string id) {
            return Status.Get(id);
        }

        public Entities.Account? GetAccount(string id) {
            return Account.Get(id);
        }

        public Entities.NotificationGroup? GetNotificationGroup(string id) {
            return NotificationGroup.Get(id);
        }

        public void Dispose() {
            Timeline.Dispose();
            timeline = null;
            Notification.Dispose();
            notification = null;
            NotificationGroup.Dispose();
            notificationGroup = null;
            Status.Dispose();
            status = null;
            Account.Dispose();
            accountEntity = null;
        }
    }
}
