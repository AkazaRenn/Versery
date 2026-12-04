using Models.Database.Abstractions;

namespace Models.Database.EntityStores;

internal sealed class Account(string id)
    : EntityStore<Entities.Account>(id, 2_000, StoreJsonContext.Default.DatabaseAccount);
