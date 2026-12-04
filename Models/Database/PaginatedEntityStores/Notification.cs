using Models.Database.Abstractions;

namespace Models.Database.PaginatedEntityStores;

internal sealed class Notification(string id)
    : PaginatedEntityStore<Entities.Notification>(id, StoreJsonContext.Default.DatabaseNotification);
