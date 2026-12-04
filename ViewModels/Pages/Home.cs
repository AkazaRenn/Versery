using Models;
using Models.Enumerations;
using ViewModels.Abstractions;
using ViewModels.Controls;

namespace ViewModels.Pages;

public sealed partial class Home: PaginatedViewModelCollection<Timeline, Models.Entities.Timeline> {
    protected override Timeline CreateViewModel(Models.Entities.Timeline entity, int version) {
        return new(entity, version);
    }

    protected override Page<Models.Entities.Timeline> GetFromDatabase(uint count, string? afterId = null) {
        return client.GetTimeline(count, afterId);
    }

    protected override async Task<Page<Models.Entities.Timeline>> GetFromServer(uint count, string? afterId = null) {
        return await client.GetTimelineFromServer(TimelineType.Home, count, afterId);
    }
}
