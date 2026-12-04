using AkazaRenn.Windows.LocalSettings;

namespace Models.DataPersistence;

public sealed partial class Settings {
    [ObservableSetting]
    public partial string ActiveUser { get; set; } = string.Empty;
}
