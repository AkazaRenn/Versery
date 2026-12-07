using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Windows.Storage;

namespace Models.Utilities;

public interface IJsonFile<T> {
    static abstract JsonTypeInfo<T> TypeInfo { get; }
}

public abstract class JsonFile<T> where T : JsonFile<T>, IJsonFile<T>, new() {
    public static T Load(string id) {
        var path = GetPath(id);
        var value = File.Exists(path)
            ? JsonSerializer.Deserialize(File.ReadAllText(path), T.TypeInfo) ?? new()
            : new();
        value.id = id;
        return value;
    }

    public void Save() {
        using var _ = ioLock.LockSynced();
        SaveInternal();
    }

    public async Task SaveAsync() {
        using var _ = await ioLock.Lock();
        await Task.Run(SaveInternal);
    }

    private void SaveInternal() {
        var path = GetPath(id);
        var directory = Path.GetDirectoryName(path)!;
        var temporaryPath = Path.GetTempFileName();
        Directory.CreateDirectory(directory);
        try {
            File.WriteAllText(temporaryPath, JsonSerializer.Serialize((T)this, T.TypeInfo));
            File.Move(temporaryPath, path, true);
        } finally {
            File.Delete(temporaryPath);
        }
    }

    private readonly AsyncLock ioLock = new();
    protected string id = string.Empty;

    private static string GetPath(string id) {
        if (string.IsNullOrWhiteSpace(id)) {
            throw new ArgumentException("ID cannot be null or whitespace.", nameof(id));
        }
        return Path.Combine(ApplicationData.Current.LocalFolder.Path, id, $"{typeof(T).Name}.json");
    }
}
