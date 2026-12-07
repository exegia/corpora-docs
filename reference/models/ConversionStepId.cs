[JsonConverter(typeof(JsonStringEnumConverter<ConversionStepId>))]
public enum ConversionStepId
{
    [JsonStringEnumMemberName("receive")] Receive,
    [JsonStringEnumMemberName("validate")] Validate,
    [JsonStringEnumMemberName("convert")] Convert,
    [JsonStringEnumMemberName("index")] Index
}
