using CommunityToolkit.Mvvm.Messaging;
using Models.DataPersistence;
using Models.Server.Entities;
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
        UpdateUserData(userId);
    }

    private async void UpdateUserData(string userId, CredentialAccount? account = null, Instance? instance = null) {
        UserData ??= new(userId);
        UserData.User = account ?? await server.Accounts.GetAccountVerifyCredentials();
        UserData.Instance = instance ?? await server.Instance.GetInstanceV2();
        UserData.Emojis = [.. (await server.CustomEmojis.GetCustomEmojis()).Where(x => x.VisibleInPicker)];
    }

    internal async Task NewUser(string instanceId, string accessToken) {
        instanceId = instanceId.Trim().ToLowerInvariant();
        accessToken = accessToken.Trim();
        server = new(instanceId, accessToken);
        var account = await server.Accounts.GetAccountVerifyCredentials();
        var instance = await server.Instance.GetInstanceV2();
        var canonicalInstance = instance.Domain.Trim().ToLowerInvariant();
        var userId = $"{account.Username}@{canonicalInstance}";
        UpdateUserData(userId, account, instance);

        database?.Dispose();
        database = new(userId);

        Credentials.AddAccessToken(userId, accessToken);
        applicationStates.ActiveUser = userId;

        StrongReferenceMessenger.Default.Send(new Messages.SignInCompleted());
    }
}
