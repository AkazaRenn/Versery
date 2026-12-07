using CommunityToolkit.Mvvm.Messaging;
using Models.DataPersistence;
using Models.Utilities;

namespace Models;

public sealed partial class Client {
    private readonly Settings applicationStates = Services.Get<Settings>();

    public bool SignedIn => server is not null && database is not null && UserData is not null;
    public UserData UserData { get; private set; } = null!;

    public Client() {
        // Flushes pending writes and closes the stores on exit
        AppDomain.CurrentDomain.ProcessExit += (_, _) => database?.Dispose();

        var userId = applicationStates.ActiveUser;
        if (string.IsNullOrWhiteSpace(userId)) {
            return;
        }
        database = new(userId);
        UserData = new(userId);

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

        UpdateUserData();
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
        applicationStates.ActiveUser = userId;

        database?.Dispose();
        database = new(userId);
        UserData = new(userId) {
            User = account,
            Instance = instance,
            Emojis = emojis,
        };

        StrongReferenceMessenger.Default.Send(new Messages.SignInCompleted());
    }

    private async void UpdateUserData() {
        var userData = UserData;
        int retryIntervalMs = 10000;
        const int maxRetries = 5;
        for (int i = 0; i < maxRetries; i++) {
            if (!ReferenceEquals(userData, UserData)) {
                return;
            }
            try {
                userData.User = await server.Accounts.GetAccountVerifyCredentials();
                userData.Instance = await server.Instance.GetInstanceV2();
                userData.Emojis = (await server.CustomEmojis.GetCustomEmojis()).Where(x => x.VisibleInPicker).ToCollection();
                return;
            } catch (Exception) {
                await Task.Delay(retryIntervalMs);
                retryIntervalMs *= 2;
            }
        }
    }
}
