

using CommunityToolkit.Mvvm.ComponentModel;
using Model.DataPersistence;
using Model.Utilities;
using ViewModel.Abstractions;
using ViewModel.Extensions;

namespace ViewModel.Shared;

public sealed partial class Account: CachedViewModel<Account, Model.Entities.Account>, ICachedViewModel<Account, Model.Entities.Account> {
    public string AccountName { get; }

    [ObservableProperty]
    public partial Html? DisplayName { get; private set; } = null;
    [ObservableProperty]
    public partial Uri? AvatarRemote { get; private set; } = null;
    [ObservableProperty]
    public partial Uri? Avatar { get; private set; } = null;

    private Account(Model.Entities.Account account, int version) : base(account, version) {
        AccountName = $"@{account.Acct}";
    }

    protected override void Apply(Model.Entities.Account account, int version) {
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

    static Account ICachedViewModel<Account, Model.Entities.Account>.New(Model.Entities.Account account, int version) => new(account, version);
    public static Model.Entities.Account GetEntity(string id) => client.GetAccount(id) ?? throw new InvalidOperationException($"Account {id} was not found.");
}