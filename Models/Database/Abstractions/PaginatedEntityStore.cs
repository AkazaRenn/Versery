using Models.Interfaces;
using System.Text.Json.Serialization.Metadata;

namespace Models.Database.Abstractions;

internal abstract class PaginatedEntityStore<T>(string id, JsonTypeInfo<T> typeInfo): EntityStore<T>(id, 0, typeInfo)
    where T : class, IDatabaseEntity {
    public T[] Get(string? id, uint afterCount, uint beforeCount) {
        if (afterCount == 0 && beforeCount == 0) {
            return [];
        }
        if (id is not null && afterCount > 0 && beforeCount > 0) {
            if (!Db.TryGet(id, out var anchor)) {
                return [];
            }

            var after = Db.GetDescending(id).Take((int)afterCount);
            var before = Db.GetAscending(id).Take((int)beforeCount);
            return [.. before.Reverse(), anchor, .. after];
        }
        return afterCount > 0
            ? [.. Db.GetDescending(id).Take((int)afterCount)]
            : [.. Db.GetAscending(id).Take((int)beforeCount)];
    }

    public void Add(IEnumerable<T> entities, bool drop = false) {
        if (drop) {
            Drop();
        }

        base.Add(entities);
    }
}
