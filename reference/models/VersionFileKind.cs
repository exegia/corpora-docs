[JsonConverter(typeof(JsonStringEnumConverter<VersionFileKind>))]
public enum VersionFileKind
{
    [JsonStringEnumMemberName("added")] Added,
    [JsonStringEnumMemberName("modified")] Modified,
    [JsonStringEnumMemberName("deleted")] Deleted
}
