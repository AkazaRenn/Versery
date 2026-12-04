using Models.Database.EntityStores;
using Models.Database.PaginatedEntityStores;
using Models.Utilities;

namespace Models;

public sealed partial class Client {
    private Database database = null!;

    public Page<Entities.Timeline> GetTimeline(uint count, string? afterId = null) {
        var timelines = database.Timeline.Get(count, afterId).ToArray();
        return new(timelines, timelines.Length >= count);
    }

    public Entities.Timeline[] AddTimeline(IEnumerable<Models.Server.Entities.Status> serverStatuses, string? afterId = null) {
        serverStatuses = serverStatuses.ToCollection();
        var flattened = serverStatuses.Flattened.DistinctBy(x => x.Id).ToCollection();
        database.Status.Add(flattened.Select(x => new Entities.Status(x)));
        var accounts = flattened.DistinctBy(x => x.Account.Id).Select(x => new Entities.Account(x.Account));
        database.Account.Add(accounts);

        var dbTimelines = serverStatuses.Select(x => new Entities.Timeline(x)).ToArray();
        database.Timeline.Add(dbTimelines, afterId is null);
        return dbTimelines;
    }

    public Page<Entities.Notification> GetNotification(uint count, string? afterId = null) {
        var notifications = database.Notification.Get(count, afterId).ToArray();
        return new(notifications, notifications.Length >= count);
    }

    public Entities.Notification[] AddNotification(Models.Server.Entities.GroupedNotificationsResults notifications, string? afterId = null) {
        var flattened = notifications.Statuses.Flattened.DistinctBy(x => x.Id).ToCollection();
        database.Status.Add(flattened.Select(x => new Entities.Status(x)));
        var accounts = notifications.Accounts.Concat(flattened.Select(x => x.Account)).DistinctBy(x => x.Id).Select(x => new Entities.Account(x));
        database.Account.Add(accounts);

        database.NotificationGroup.Add(notifications.NotificationGroups.Select(x => new Entities.NotificationGroup(x)));

        var dbNotifications = notifications.NotificationGroups.Select(x => new Entities.Notification(x)).ToArray();
        database.Notification.Add(dbNotifications, afterId is null);
        return dbNotifications;
    }

    public Entities.Status? GetStatus(string id) {
        return database.Status.Get(id);
    }

    public Entities.Status AddStatus(Models.Server.Entities.Status serverStatus) {
        var flattened = serverStatus.Flattened.DistinctBy(x => x.Id).ToCollection();
        var flattenedConverted = flattened.Select(x => new Entities.Status(x));
        database.Status.Add(flattenedConverted);
        var accounts = flattened.DistinctBy(x => x.Account.Id).Select(x => new Entities.Account(x.Account));
        database.Account.Add(accounts);

        return flattenedConverted.First();
    }

    public Entities.Account? GetAccount(string id) {
        return database.Account.Get(id);
    }

    public Entities.NotificationGroup? GetNotificationGroup(string id) {
        return database.NotificationGroup.Get(id);
    }

    private sealed class Database(string account): IDisposable {
        public Timeline? timeline = new(account);
        public Timeline Timeline => timeline ?? throw new ObjectDisposedException(nameof(Database));
        public Notification? notification = new(account);
        public Notification Notification => notification ?? throw new ObjectDisposedException(nameof(Database));
        public NotificationGroup? notificationGroup = new(account);
        public NotificationGroup NotificationGroup => notificationGroup ?? throw new ObjectDisposedException(nameof(Database));
        public Status? status = new(account);
        public Status Status => status ?? throw new ObjectDisposedException(nameof(Database));
        public Account? accountEntity = new(account);
        public Account Account => accountEntity ?? throw new ObjectDisposedException(nameof(Database));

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
