using Models.Enumerations;
using Models.Server;
using Models.Server.Entities;
using Refit;

namespace Models;

public sealed partial class Client {
    private Server server = null!;

    private readonly Lock instanceLock = new();
    public Task<Instance> InstanceTask {
        get {
            lock (instanceLock) {
                return field ??= server.Instance.GetInstanceV2();
            }
        }
    } = null;

    private readonly Lock accountLock = new();
    public Task<CredentialAccount> AccountTask {
        get {
            lock (accountLock) {
                return field ??= server.Accounts.GetAccountVerifyCredentials();
            }
        }
    } = null;

    private readonly Lock emojisLock = new();
    public Task<IReadOnlyList<CustomEmoji>> EmojisTask {
        get {
            lock (emojisLock) {
                return field ??= GetCustomEmojisVisibleInPicker();
            }
        }
    } = null;
    private async Task<IReadOnlyList<CustomEmoji>> GetCustomEmojisVisibleInPicker() {
        return [.. (await server.CustomEmojis.GetCustomEmojis()).Where(x => x.VisibleInPicker)];
    }

    public async Task<Page<Entities.Timeline>> GetTimelineFromServer(
        TimelineType type,
        uint count,
        string? afterId = null,
        string? beforeId = null) {
        var response = type switch {
            TimelineType.Home => await server.Timelines.GetTimelineHome(
                limit: (int)count, max_id: afterId, min_id: beforeId),
            TimelineType.Federated => await server.Timelines.GetTimelinePublic(
                limit: (int)count, local: false, max_id: afterId, min_id: beforeId),
            TimelineType.Local => await server.Timelines.GetTimelinePublic(
                limit: (int)count, local: true, max_id: afterId, min_id: beforeId),
            _ => throw new ArgumentException("Invalid timeline type", nameof(type)),
        };

        var nextLink = Refit.GeneratedPaging.NextLink(response, "Link");
        var timelines = AddTimeline(
            response.Content ?? [],
            drop: afterId is null && beforeId is null);
        return new(timelines, nextLink is not null);
    }

    public async Task<Page<Entities.Notification>> GetNotificationFromServer(uint count, string? afterId = null) {
        var response = await server.Notifications.GetNotificationsV2(limit: (int)count, max_id: afterId);

        var nextLink = Refit.GeneratedPaging.NextLink(response, "Link");
        var notifications = response.Content is not null ? AddNotification(response.Content, afterId) : [];
        return new(notifications, nextLink is not null);
    }

    public async Task PostStatus(TextStatus textStatus) {
        await server.Status.CreateStatus(textStatus);
    }

    public async Task<Status> FavouriteStatus(string id, bool state) {
        var status = state ? await server.Status.PostStatusFavourite(id) : await server.Status.PostStatusUnfavourite(id);
        return AddStatus(status);
    }

    public async Task<Status> ReblogStatus(string id, bool state) {
        var status = state ? await server.Status.PostStatusReblog(id) : await server.Status.PostStatusUnreblog(id);
        return AddStatus(status);
    }

    private sealed class Server {
        public IAccountsApi Accounts { get; }
        public ICustomEmojisApi CustomEmojis { get; }
        public IInstanceApi Instance { get; }
        public INotificationsApi Notifications { get; }
        public IStatusesApi Status { get; }
        public ITimelinesApi Timelines { get; }

        public Server(string instance, string accessToken) {
            var httpClient = new HttpClient() {
                BaseAddress = new($"https://{instance}")
            };
            httpClient.DefaultRequestHeaders.Authorization = new("Bearer", accessToken);
            var refitSettings = Services.Get<RefitSettings>();

            Accounts = RestService.ForGenerated<IAccountsApi>(httpClient, refitSettings);
            CustomEmojis = RestService.ForGenerated<ICustomEmojisApi>(httpClient, refitSettings);
            Instance = RestService.ForGenerated<IInstanceApi>(httpClient, refitSettings);
            Notifications = RestService.ForGenerated<INotificationsApi>(httpClient, refitSettings);
            Status = RestService.ForGenerated<IStatusesApi>(httpClient, refitSettings);
            Timelines = RestService.ForGenerated<ITimelinesApi>(httpClient, refitSettings);
        }
    }
}
