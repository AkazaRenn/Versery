using Models.Interfaces;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Windows.Storage;
using ZoneTree;
using ZoneTree.Comparers;
using ZoneTree.Serializers;

namespace Models.Database;

internal sealed class Store<T>: IDisposable
    where T : IDatabaseEntity {
    private static readonly string root = ApplicationData.Current.LocalFolder.Path;

    private IZoneTree<string, T>? tree;
    private IZoneTree<string, T> Tree => tree ?? throw new ObjectDisposedException(nameof(Store<>));
    private readonly IMaintainer maintainer;
    private readonly string accountId;
    private readonly string name;

    public Store(string accountId, string name, int maxItemCount, JsonTypeInfo<T> typeInfo) {
        this.accountId = accountId;
        this.name = name;

        try {
            tree = CreateTree(maxItemCount, typeInfo);
        } catch (Exception) {
            Directory.Delete(DataDirectory, true);
            tree = CreateTree(maxItemCount, typeInfo);
        }

        maintainer = tree.CreateMaintainer();
    }

    private IZoneTree<string, T> CreateTree(int maxItemCount, JsonTypeInfo<T> typeInfo) {
        var factory = new ZoneTreeFactory<string, T>()
            .SetDataDirectory(DataDirectory)
            .SetComparer(new IdComparer())
            .SetKeySerializer(new Utf8StringSerializer())
            .SetValueSerializer(new JsonValueSerializer(typeInfo))
            .SetIsDeletedDelegate((in key, in value) =>
                (value is null) ||
                (value.ExpiresAt < DateTimeOffset.UtcNow));
        if (maxItemCount > 0) {
            factory = factory.SetMutableSegmentMaxItemCount(maxItemCount);
        }

        return factory.OpenOrCreate();
    }

    public bool TryGet(string id, [NotNullWhen(true)] out T? value) {
        return Tree.TryGet(id, out value) && (value is not null);
    }

    public bool Contains(string id) {
        return Tree.ContainsKey(id);
    }

    public void Upsert(string id, T value) {
        Tree.Upsert(id, value);
    }

    public bool Remove(string id) {
        return Tree.TryDelete(id, out _);
    }

    public string DataDirectory => Path.Combine(root, accountId, name);

    public IEnumerable<T> GetAscending(string? id) {
        using var iterator = Tree.CreateIterator();
        foreach (var entity in Get(iterator, id)) {
            yield return entity;
        }
    }

    public IEnumerable<T> GetDescending(string? id) {
        using var iterator = Tree.CreateReverseIterator();
        foreach (var entity in Get(iterator, id)) {
            yield return entity;
        }
    }

    private static IEnumerable<T> Get(IZoneTreeIterator<string, T> iterator, string? id) {
        if (id is null) {
            iterator.SeekFirst();
        } else {
            iterator.Seek(id);
            if (!iterator.Next()) {
                yield break;
            }
            if (iterator.CurrentKey != id) {
                yield return iterator.CurrentValue;
            }
        }
        while (iterator.Next()) {
            yield return iterator.CurrentValue;
        }
    }

    public void Dispose() {
        maintainer.WaitForBackgroundThreads();
        maintainer.Dispose();
        Tree.Dispose();
        tree = null;
    }

    // Instance-assigned status ids sort chronologically by length, then ordinal.
    private sealed class IdComparer: IRefComparer<string> {
        public int Compare(in string x, in string y) {
            var result = x.Length.CompareTo(y.Length);
            return (result != 0) ? result : string.CompareOrdinal(x, y);
        }
    }

    private sealed class JsonValueSerializer(JsonTypeInfo<T> typeInfo): ISerializer<T> {
        private readonly ThreadLocal<byte[]?> cachedBytes = new();

        public Memory<byte> Serialize(in T entry) => JsonSerializer.SerializeToUtf8Bytes(entry, typeInfo);
        public int GetMaxByteCount(in T entry) {
            var bytes = JsonSerializer.SerializeToUtf8Bytes(entry, typeInfo);
            cachedBytes.Value = bytes;
            return bytes.Length;
        }
        public int Serialize(in T entry, Span<byte> destination) {
            var bytes = cachedBytes.Value ?? JsonSerializer.SerializeToUtf8Bytes(entry, typeInfo);
            cachedBytes.Value = null;
            bytes.CopyTo(destination);
            return bytes.Length;
        }
        public T Deserialize(Memory<byte> bytes) => JsonSerializer.Deserialize(bytes.Span, typeInfo)!;
    }
}

[JsonSerializable(typeof(Entities.Account), TypeInfoPropertyName = "DatabaseAccount")]
[JsonSerializable(typeof(Entities.Notification), TypeInfoPropertyName = "DatabaseNotification")]
[JsonSerializable(typeof(Entities.NotificationGroup), TypeInfoPropertyName = "DatabaseNotificationGroup")]
[JsonSerializable(typeof(Entities.Status), TypeInfoPropertyName = "DatabaseStatus")]
[JsonSerializable(typeof(Entities.Timeline), TypeInfoPropertyName = "DatabaseTimeline")]
internal sealed partial class StoreJsonContext: JsonSerializerContext;
