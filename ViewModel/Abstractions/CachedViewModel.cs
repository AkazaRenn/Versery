using CommunityToolkit.Mvvm.ComponentModel;
using Model.Access;
using Model.Interfaces;
using Model.Utilities;

namespace ViewModel.Abstractions;

public interface ICachedViewModel<TSelf, TEntity>
    where TSelf : ICachedViewModel<TSelf, TEntity> {
    public static abstract TSelf New(TEntity entity, int version);
    public static abstract TEntity GetEntity(string id);
}

public abstract class CachedViewModel<TSelf, TEntity>(TEntity entity, int version): ObservableObject
    where TSelf : CachedViewModel<TSelf, TEntity>, ICachedViewModel<TSelf, TEntity>
    where TEntity: IDatabaseEntity {
    protected abstract void Apply(TEntity entity, int version);

    protected virtual void UpdateNestedCachedViewModels(int version) { }
    protected virtual void SyncNestedCachedViewModels() { }

    private static readonly Dictionary<string, WeakReference<TSelf>> cache = [];
    protected static readonly Client client = Model.Services.Get<Client>();

    private readonly Sentinel<string, TSelf> sentinel = new(entity.Id, cache);

    public string Id { get; } = entity.Id;
    protected int Version { get; set; } = version;

    public void Update(int version) {
        if (Version != version) {
            Version = version;
            var entity = GetEntity();
            Apply(entity, version);
        }

        UpdateNestedCachedViewModels(version);
        SyncNestedCachedViewModels();
    }

    private TEntity GetEntity() => TSelf.GetEntity(Id);

    internal static TSelf Create(string id, int version) => Get(id) ?? Add(TSelf.GetEntity(id), version);

    private static TSelf? Get(string id) {
        lock (cache) {
            return (cache.TryGetValue(id, out var reference) && reference.TryGetTarget(out var obj)) ? obj : null;
        }
    }

    private static TSelf Add(TEntity entity, int version) {
        lock (cache) {
            if (cache.TryGetValue(entity.Id, out var reference) && reference.TryGetTarget(out var existing)) {
                return existing;
            }
            var obj = TSelf.New(entity, version);
            obj.Apply(entity, version);
            obj.SyncNestedCachedViewModels();
            cache[obj.Id] = new(obj);
            return obj;
        }
    }
}
