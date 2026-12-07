using Models.Enumerations;
using ViewModels.Abstractions;
using ViewModels.Controls;
using ViewModels.Interfaces;

namespace ViewModels.Pages;

public sealed partial class Home: PaginatedViewModelCollection<Timeline, Models.Entities.Timeline>, IPage {
    public bool CanPost => true;

    public override string PersistedScrollPosition {
        get => client.ScrollPosition?.HomeBase64 ?? string.Empty;
        set => client.ScrollPosition?.HomeBase64 = value;
    }

    protected override string PersistedScrollAnchorId {
        get => client.ScrollPosition?.HomeAnchorId ?? string.Empty;
        set => client.ScrollPosition?.HomeAnchorId = value;
    }

    protected override Timeline CreateViewModel(Models.Entities.Timeline entity, int version) {
        return new(entity, version);
    }

    protected override Models.Entities.Page<Models.Entities.Timeline> GetFromDatabase(string? id, uint afterCount, uint beforeCount) {
        return client.GetTimeline(id, afterCount, beforeCount);
    }

    protected override async Task<Models.Entities.Page<Models.Entities.Timeline>> GetFromServer(uint count, string? afterId) {
        return await client.GetTimelineFromServer(TimelineType.Home, count, afterId);
    }
}
