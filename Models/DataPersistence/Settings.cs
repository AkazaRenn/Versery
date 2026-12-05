using AkazaRenn.Windows.LocalSettings;

namespace Models.DataPersistence;

public sealed partial class Settings {
    [LocalSetting]
    public partial string ActiveUser { get; set; } = string.Empty;

    [LocalSetting]
    public partial string HomeScrollPosition { get; set; } = string.Empty;
    [LocalSetting]
    public partial string HomeScrollAnchorId { get; set; } = string.Empty;
    [LocalSetting]
    public partial string NotificationsScrollPosition { get; set; } = string.Empty;
    [LocalSetting]
    public partial string NotificationsScrollAnchorId { get; set; } = string.Empty;
}
