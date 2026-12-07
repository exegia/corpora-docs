[JsonConverter(typeof(JsonStringEnumConverter<ConversionStatus>))]
public enum ConversionStatus
{
    [JsonStringEnumMemberName("uploading")] Uploading,
    [JsonStringEnumMemberName("queued")] Queued,
    [JsonStringEnumMemberName("converting")] Converting,
    [JsonStringEnumMemberName("validating")] Validating,
    [JsonStringEnumMemberName("ready")] Ready,
    [JsonStringEnumMemberName("success")] Success,
    [JsonStringEnumMemberName("error")] Error
}
