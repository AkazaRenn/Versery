using Models.Server.Entities;
using Models.Utilities;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Models.DataPersistence;

public sealed class UserInfo(): JsonFile<UserInfo>, IJsonFile<UserInfo> {
    public static JsonTypeInfo<UserInfo> TypeInfo => UserInfoContext.Default.UserInfo;

    public CredentialAccount? Account { get; set; } = null;
    public Instance? Instance { get; set; } = null;
    public ICollection<CustomEmoji> Emojis { get; set; } = [];

    public UserInfo(string id) : this() {
        this.id = id;
    }

}

[JsonSerializable(typeof(UserInfo))]
[JsonSerializable(typeof(JsonElement))]
public partial class UserInfoContext: JsonSerializerContext { }