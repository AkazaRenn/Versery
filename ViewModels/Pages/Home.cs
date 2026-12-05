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

    protected override Timeline CreateViewModel(Models.Entities.Timeline entity, int version) {
        return new(entity, version);
    }

    protected override Models.Entities.Timeline[] GetFromDatabase(uint count, string? afterId = null) {
        return client.GetTimeline(count, afterId);
    }

    protected override async Task<Page<Models.Entities.Timeline>> GetFromServer(uint count, string? afterId = null) {
        return await client.GetTimelineFromServer(TimelineType.Home, count, afterId);
    }
}
