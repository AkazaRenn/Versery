

using CommunityToolkit.Mvvm.ComponentModel;
using Models.DataPersistence;
using Models.Utilities;
using ViewModels.Abstractions;
using ViewModels.Extensions;

namespace ViewModels.Shared;

public sealed partial class Account: CachedViewModel<Account, Models.Entities.Account>, ICachedViewModel<Account, Models.Entities.Account> {
    public string AccountName { get; }

    [ObservableProperty]
    public partial Html? DisplayName { get; private set; } = null;
    [ObservableProperty]
    public partial Uri? AvatarRemote { get; private set; } = null;
    [ObservableProperty]
    public partial Uri? Avatar { get; private set; } = null;

    private Account(Models.Entities.Account account, int version) : base(account, version) {
        AccountName = $"@{account.Acct}";
    }

    protected override void Apply(Models.Entities.Account account, int version) {
        if (DisplayName?.RawText != account.DisplayName) {
            DisplayName = new(account.DisplayName, account.Emojis.Dictionary);
        }
        if (AvatarRemote != account.Avatar) {
            AvatarRemote = account.Avatar;
            Avatar = null;
        }
    }

    internal async void DownloadAvatar() {
        var remote = AvatarRemote;
        if (Avatar is null && remote is not null) {
            var avatar = await Cache.Get(remote);
            if (AvatarRemote == remote) {
                Avatar = avatar;
            }
        }
    }

    static Account ICachedViewModel<Account, Models.Entities.Account>.New(Models.Entities.Account account, int version) => new(account, version);
    public static Models.Entities.Account GetEntity(string id) => client.GetAccount(id) ?? throw new InvalidOperationException($"Account {id} was not found.");
}