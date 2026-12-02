using CommunityToolkit.Mvvm.Messaging;
using Model.DataPersistence;
using Model.Utilities;

namespace Model;

public sealed partial class Client {
    private readonly ApplicationStates applicationStates = Services.Get<ApplicationStates>();

    public bool SignedIn => server is not null && database is not null;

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
    }

    internal async Task NewUser(string instanceId, string accessToken) {
        instanceId = instanceId.Trim().ToLowerInvariant();
        accessToken = accessToken.Trim();
        server = new(instanceId, accessToken);
        var account = await AccountTask;
        var instance = await InstanceTask;
        var canonicalInstance = instance.Domain.Trim().ToLowerInvariant();
        var userId = $"{account.Username}@{canonicalInstance}";

        database?.Dispose();
        database = new(userId);

        Credentials.AddAccessToken(userId, accessToken);
        applicationStates.ActiveUser = userId;

        StrongReferenceMessenger.Default.Send(new Messages.SignInCompleted());
    }
}
