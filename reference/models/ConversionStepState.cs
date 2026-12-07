[JsonConverter(typeof(JsonStringEnumConverter<ConversionStepState>))]
public enum ConversionStepState
{
    [JsonStringEnumMemberName("pending")] Pending,
    [JsonStringEnumMemberName("active")] Active,
    [JsonStringEnumMemberName("completed")] Completed,
    [JsonStringEnumMemberName("failed")] Failed
}
