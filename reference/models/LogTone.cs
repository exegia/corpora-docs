[JsonConverter(typeof(JsonStringEnumConverter<LogTone>))]
public enum LogTone
{
    [JsonStringEnumMemberName("info")] Info,
    [JsonStringEnumMemberName("success")] Success,
    [JsonStringEnumMemberName("error")] Error
}
