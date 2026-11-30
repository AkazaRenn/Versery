using CommunityToolkit.Mvvm.ComponentModel;
using Model;
using Model.Access;
using System.Collections.ObjectModel;
using ViewModel.Abstractions;
using ViewModel.Controls;
using ViewModel.Enumerations;
using ViewModel.Extensions;
using ViewModel.Interfaces;

namespace ViewModel.Shared;

public sealed partial class NotificationGroup: CachedViewModel<NotificationGroup>, ICachedViewModel<NotificationGroup> {
    private static readonly Client client = Model.Services.Get<Client>();
    private int version = 0;
    [ObservableProperty]
    public partial int RemainingNotificationsCount { get; private set; } = 0;
    public NotificationType Type { get; } = NotificationType.Unknown;

    [ObservableProperty]
    public partial DateTimeOffset LatestPageNotificationAt { get; private set; } = DateTimeOffset.MinValue;
    public ObservableCollection<Account> SampleAccounts { get; } = [];
    public Status? Status { get; } = null;
    [ObservableProperty]
    public partial Html? SupplementalContent { get; private set; } = null;

    private NotificationGroup(string groupKey) : base(groupKey) {
        var group = client.GetNotificationGroup(groupKey)!;
        RemainingNotificationsCount = group.NotificationsCount - group.SampleAccountIds.Count;
        Type = group.Type.Client;
        LatestPageNotificationAt = group.LatestPageNotificationAt ?? LatestPageNotificationAt;

        foreach (var accountId in group.SampleAccountIds) {
            SampleAccounts.Add(Account.Create(accountId));
        }
        if (!string.IsNullOrWhiteSpace(group.StatusId)) {
            Status = Status.Create(group.StatusId);
            SupplementalContent = Status.PostBody;
        }
        if ((Type == NotificationType.Follow) && group.SampleAccountIds.Count > 0) {
            var account = client.GetAccount(group.SampleAccountIds.First());
            if (account is not null) {
                SupplementalContent = new() {
                    RawText = account.Note,
                    Emojis = account.Emojis.Dictionary,
                };
            }
        }
    }

    static NotificationGroup ICachedViewModel<NotificationGroup>.New(string id) => new(id);

    internal void Update(int version) {
        if (this.version == version) {
            return;
        }

        this.version = version;
        Status?.Update(version);
        foreach (var account in SampleAccounts) {
            account.Update(version);
        }
    }

    internal void DownloadMedia() {
        Status?.DownloadMedia();
        foreach (var account in SampleAccounts) {
            account.DownloadAvatar();
        }
    }
}
