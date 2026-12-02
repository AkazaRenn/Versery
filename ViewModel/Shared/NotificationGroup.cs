using CommunityToolkit.Mvvm.ComponentModel;
using Model.Utilities;
using System.Collections.ObjectModel;
using ViewModel.Abstractions;
using ViewModel.Controls;
using ViewModel.Enumerations;
using ViewModel.Extensions;

namespace ViewModel.Shared;

public sealed partial class NotificationGroup: CachedViewModel<NotificationGroup, Model.Entities.NotificationGroup>, ICachedViewModel<NotificationGroup, Model.Entities.NotificationGroup> {
    public NotificationType Type { get; } = NotificationType.Unknown;
    public Status? Status { get; } = null;
    public string PageMinId { get; private set; } = string.Empty;
    public ObservableCollection<Account> SampleAccounts { get; } = [];

    [ObservableProperty]
    public partial int RemainingNotificationsCount { get; private set; } = 0;
    [ObservableProperty]
    public partial DateTimeOffset LatestPageNotificationAt { get; private set; } = DateTimeOffset.MinValue;
    [ObservableProperty]
    public partial Html? SupplementalContent { get; private set; } = null;

    private NotificationGroup(Model.Entities.NotificationGroup group, int version) : base(group, version) {
        Type = group.Type.Client;
        if (!string.IsNullOrWhiteSpace(group.StatusId)) {
            Status = Status.Create(group.StatusId, version);
        }
    }

    protected override void Apply(Model.Entities.NotificationGroup group, int version) {
        PageMinId = group.PageMinId ?? string.Empty;
        if (!SampleAccounts.Select(x => x.Id).SequenceEqual(group.SampleAccountIds)) {
            var accounts = group.SampleAccountIds.Select(id => Account.Create(id, version)).ToArray();
            SampleAccounts.Clear();
            foreach (var account in accounts) {
                SampleAccounts.Add(account);
            }
        }
        RemainingNotificationsCount = group.NotificationsCount - group.SampleAccountIds.Count;
        LatestPageNotificationAt = group.LatestPageNotificationAt ?? DateTimeOffset.MinValue;
    }

    protected override void UpdateNestedCachedViewModels(int version) {
        Status?.Update(version);
        foreach (var account in SampleAccounts) {
            account.Update(version);
        }
    }

    protected override void SyncNestedCachedViewModels() {
        if (Type == NotificationType.Follow && SampleAccounts.Count > 0) {
            var accountId = SampleAccounts[0].Id;
            var account = client.GetAccount(accountId) ?? throw new InvalidOperationException($"Account {accountId} was not found.");
            if (SupplementalContent?.RawText != account.Note) {
                SupplementalContent = new(account.Note, account.Emojis.Dictionary);
            }
        } else {
            SupplementalContent = Status?.PostBody;
        }
    }

    internal void DownloadMedia() {
        Status?.DownloadMedia();
        foreach (var account in SampleAccounts) {
            account.DownloadAvatar();
        }
    }

    static NotificationGroup ICachedViewModel<NotificationGroup, Model.Entities.NotificationGroup>.New(Model.Entities.NotificationGroup group, int version) => new(group, version);
    public static Model.Entities.NotificationGroup GetEntity(string id) => client.GetNotificationGroup(id) ?? throw new InvalidOperationException($"Notification group {id} was not found.");
}
