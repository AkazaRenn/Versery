using Models.Utilities;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Models.DataPersistence;

public sealed class ScrollPosition(): JsonFile<ScrollPosition>, IJsonFile<ScrollPosition> {
    public string HomeAnchorId { get; set; } = string.Empty;
    public string HomeBase64 {
        get;
        set {
            if (field != value) {
                field = value;
                SaveAfterChange(value);
            }
        }
    } = string.Empty;
    public string NotificationsAnchorId { get; set; } = string.Empty;
    public string NotificationsBase64 {
        get;
        set {
            if (field != value) {
                field = value;
                SaveAfterChange(value);
            }
        }
    } = string.Empty;

    public static JsonTypeInfo<ScrollPosition> TypeInfo => ScrollPositionContext.Default.ScrollPosition;
    public ScrollPosition(string id) : this() {
        this.id = id;
    }

    private void SaveAfterChange(string value) {
        if (string.IsNullOrWhiteSpace(id)) {
            return;
        }
        if (string.IsNullOrWhiteSpace(value)) {
            _ = SaveAsync();
        } else {
            Save();
        }
    }
}

[JsonSerializable(typeof(ScrollPosition))]
public partial class ScrollPositionContext: JsonSerializerContext { }