using Models.Server.Entities;
using Models.Utilities;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Windows.Storage;

namespace Models.DataPersistence;

public class UserData {
    private static readonly AsyncLock writeLock = new();
    private readonly string account;

    public CredentialAccount? User {
        get;
        internal set {
            if (field == value) {
                return;
            }
            field = value;
            Set(value);
        }
    }
    public Instance? Instance {
        get;
        internal set {
            if (field == value) {
                return;
            }
            field = value;
            Set(value);
        }
    }
    public ICollection<CustomEmoji> Emojis {
        get;
        internal set {
            if (field == value) {
                return;
            }
            field = value;
            Set(value);
        }
    }

    public UserData(string account) {
        this.account = account;
        User = Get<CredentialAccount>(nameof(User));
        Instance = Get<Instance>(nameof(Instance));
        Emojis = Get<CustomEmoji[]>(nameof(Emojis)) ?? [];
    }

    private T? Get<T>(string propertyName) where T : class {
        try {
            var path = Path.Combine(ApplicationData.Current.LocalFolder.Path, account, $"{propertyName}.json");
            var json = File.ReadAllText(path);
            if (JsonSerializer.Deserialize<T>(json) is { } value) {
                return value;
            } else {
                return null;
            }
        } catch (Exception) {
            return null;
        }
    }

    private async void Set<T>(T value, [CallerMemberName] string? propertyName = null) {
        if (string.IsNullOrEmpty(propertyName)) {
            throw new ArgumentException("Property name cannot be null or empty.", nameof(propertyName));
        }

        using var _ = await writeLock.Lock();
        await Task.Run(() => {
            var path = Path.Combine(ApplicationData.Current.LocalFolder.Path, account);
            Directory.CreateDirectory(path);
            path = Path.Combine(path, $"{propertyName}.json");
            var json = JsonSerializer.Serialize(value);
            File.WriteAllText(path, json);
        });
    }
}