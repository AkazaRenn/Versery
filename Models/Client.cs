using CommunityToolkit.Mvvm.Messaging;
using Models.DataPersistence;
using Models.Utilities;
using System.Diagnostics.CodeAnalysis;

namespace Models;

public sealed partial class Client {
    private readonly Settings settings = Services.Get<Settings>();

    [MemberNotNullWhen(true, nameof(server), nameof(database))]
    private bool SignedIn => server is not null && database is not null;

    public UserInfo? UserInfo { get; private set; } = null;
    public ScrollPosition? ScrollPosition { get; private set; } = null;

    public event Action? UserInfoUpdated;

    public Client() {
        // Flushes pending writes and closes the stores on exit
        AppDomain.CurrentDomain.ProcessExit += (_, _) => database?.Dispose();

        var userId = settings.ActiveUser;
        if (string.IsNullOrWhiteSpace(userId)) {
            return;
        }
        database = new(userId);
        UserInfo = UserInfo.Load(userId);
        ScrollPosition = ScrollPosition.Load(userId);

        var split = userId.Split('@');
        if (split.Length != 2) {
            return;
        }
        var instanceId = split.Last();
        var accessToken = Credentials.GetAccessToken(userId);
        if (string.IsNullOrWhiteSpace(accessToken)) {
            return;
        }
        server = new(instanceId, accessToken);

        UpdateUserInfo();
    }

    internal async Task NewUser(string instanceId, string accessToken) {
        instanceId = instanceId.Trim().ToLowerInvariant();
        accessToken = accessToken.Trim();

        server = new(instanceId, accessToken);
        var account = await server.Accounts.GetAccountVerifyCredentials();
        var instance = await server.Instance.GetInstanceV2();
        var emojis = (await server.CustomEmojis.GetCustomEmojis()).Where(x => x.VisibleInPicker).ToCollection();
        var canonicalInstance = instance.Domain.Trim().ToLowerInvariant();
        var userId = $"{account.Username}@{canonicalInstance}";

        Credentials.AddAccessToken(userId, accessToken);

        database?.Dispose();
        database = new(userId);
        UserInfo = new(userId) {
            Account = account,
            Instance = instance,
            Emojis = emojis,
        };
        ScrollPosition = ScrollPosition.Load(userId);
        settings.ActiveUser = userId;

        StrongReferenceMessenger.Default.Send(new Messages.SignInCompleted());
    }

    private async void UpdateUserInfo() {
        if (UserInfo is null) {
            return;
        }
        if (!SignedIn) {
            return;
        }

        var server = this.server;
        var userInfo = UserInfo;
        int retryIntervalMs = 10000;
        int retries = 5;
        bool updated = false;
        for (; retries > 0; retries--) {
            if (!ReferenceEquals(server, this.server) ||
                !ReferenceEquals(userInfo, UserInfo)) {
                return;
            }
            await Task.Run(async () => {
                try {
                    userInfo.Account = await server.Accounts.GetAccountVerifyCredentials();
                    userInfo.Instance = await server.Instance.GetInstanceV2();
                    userInfo.Emojis = (await server.CustomEmojis.GetCustomEmojis()).Where(x => x.VisibleInPicker).ToCollection();
                    await userInfo.SaveAsync();
                    updated = true;
                    return;
                } catch (Exception) {
                    await Task.Delay(retryIntervalMs);
                    retryIntervalMs *= 2;
                }
            });
        }
        if (updated) {
            UserInfoUpdated?.Invoke();
        }
    }
}
