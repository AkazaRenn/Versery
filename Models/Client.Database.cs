using Models.Database.EntityStores;
using Models.Database.PaginatedEntityStores;
using Models.Utilities;

namespace Models;

public sealed partial class Client {
    private Database? database = null;

    public Entities.Page<Entities.Timeline> GetTimeline(string? id, uint afterCount, uint beforeCount) {
        if (!SignedIn) {
            return new([]);
        }

        var timelines = database.Timeline.Get(id, afterCount, beforeCount);
        return new(timelines, timelines.Length >= (afterCount + beforeCount + (id is null ? 0 : 1)));
    }

    public Entities.Timeline[] AddTimeline(IEnumerable<Models.Server.Entities.Status> serverStatuses, bool drop = false) {
        if (!SignedIn) {
            return [];
        }

        serverStatuses = serverStatuses.ToCollection();
        var flattened = serverStatuses.Flattened.DistinctBy(x => x.Id).ToCollection();
        database.Status.Add(flattened.Select(x => new Entities.Status(x)));
        var accounts = flattened.DistinctBy(x => x.Account.Id).Select(x => new Entities.Account(x.Account));
        database.Account.Add(accounts);

        var dbTimelines = serverStatuses.Select(x => new Entities.Timeline(x)).ToArray();
        database.Timeline.Add(dbTimelines, drop);
        return dbTimelines;
    }

    public Entities.Page<Entities.Notification> GetNotification(string? id, uint afterCount, uint beforeCount) {
        if (!SignedIn) {
            return new([]);
        }

        var notifications = database.Notification.Get(id, afterCount, beforeCount);
        return new(notifications, notifications.Length >= (afterCount + beforeCount + (id is null ? 0 : 1)));
    }

    public Entities.Notification[] AddNotification(Models.Server.Entities.GroupedNotificationsResults notifications, string? afterId = null) {
        if (!SignedIn) {
            return [];
        }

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
        if (!SignedIn) {
            return null;
        }

        return database.Status.Get(id);
    }

    public Entities.Status AddStatus(Models.Server.Entities.Status serverStatus) {
        if (!SignedIn) {
            throw new InvalidOperationException("Not signed in.");
        }

        var flattened = serverStatus.Flattened.DistinctBy(x => x.Id).ToCollection();
        var flattenedConverted = flattened.Select(x => new Entities.Status(x));
        database.Status.Add(flattenedConverted);
        var accounts = flattened.DistinctBy(x => x.Account.Id).Select(x => new Entities.Account(x.Account));
        database.Account.Add(accounts);

        return flattenedConverted.First();
    }

    public Entities.Account? GetAccount(string id) {
        if (!SignedIn) {
            return null;
        }

        return database.Account.Get(id);
    }

    public Entities.NotificationGroup? GetNotificationGroup(string id) {
        if (!SignedIn) {
            return null;
        }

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
