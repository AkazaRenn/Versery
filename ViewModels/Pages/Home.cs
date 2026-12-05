using Models;
using Models.DataPersistence;
using Models.Enumerations;
using ViewModels.Abstractions;
using ViewModels.Controls;

namespace ViewModels.Pages;

public sealed partial class Home: PaginatedViewModelCollection<Timeline, Models.Entities.Timeline> {
    private readonly Settings settings = Services.Get<Settings>();

    public override string PersistedScrollPosition {
        get => settings.HomeScrollPosition;
        set => settings.HomeScrollPosition = value;
    }
    protected override string PersistedScrollAnchorId {
        get => settings.HomeScrollAnchorId;
        set => settings.HomeScrollAnchorId = value;
    }

    protected override Timeline CreateViewModel(Models.Entities.Timeline entity, int version) {
        return new(entity, version);
    }

    protected override Models.Entities.Timeline[] GetFromDatabase(string? id, uint afterCount, uint beforeCount) {
        return client.GetTimeline(id, afterCount, beforeCount);
    }

    protected override async Task<Page<Models.Entities.Timeline>> GetFromServer(uint count, string? afterId, string? beforeId) {
        return await client.GetTimelineFromServer(TimelineType.Home, count, afterId, beforeId);
    }
}
