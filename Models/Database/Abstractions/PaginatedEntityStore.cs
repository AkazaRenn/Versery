using Models.Interfaces;
using System.Text.Json.Serialization.Metadata;

namespace Models.Database.Abstractions;

internal abstract class PaginatedEntityStore<T>(string id, JsonTypeInfo<T> typeInfo): EntityStore<T>(id, 0, typeInfo)
    where T : class, IDatabaseEntity {
    public T[] Get(
        uint count,
        string? afterId = null,
        string? beforeId = null,
        string? aroundId = null) {
        return Db.Get(count, afterId, beforeId, aroundId);
    }

    public void Add(IEnumerable<T> entities, bool drop = false) {
        if (drop) {
            Drop();
        }

        base.Add(entities);
    }
}
