[JsonConverter(typeof(JsonStringEnumConverter<CategoryType>))]
public enum CategoryType
{
    [JsonStringEnumMemberName("biblical")] Biblical,
    [JsonStringEnumMemberName("religious")] Religious,
    [JsonStringEnumMemberName("literary")] Literary,
    [JsonStringEnumMemberName("historical")] Historical,
    [JsonStringEnumMemberName("paratext")] Paratext
}
