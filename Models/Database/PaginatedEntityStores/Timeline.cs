using Models.Database.Abstractions;

namespace Models.Database.PaginatedEntityStores;

internal sealed class Timeline(string id)
    : PaginatedEntityStore<Entities.Timeline>(id, StoreJsonContext.Default.DatabaseTimeline);
