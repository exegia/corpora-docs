[JsonConverter(typeof(JsonStringEnumConverter<InlineKind>))]
public enum InlineKind
{
    [JsonStringEnumMemberName("emphasis")] Emphasis,
    [JsonStringEnumMemberName("strong")] Strong,
    [JsonStringEnumMemberName("quote")] Quote,
    [JsonStringEnumMemberName("note")] Note,
    [JsonStringEnumMemberName("reference")] Reference,
    [JsonStringEnumMemberName("foreign")] Foreign,
    [JsonStringEnumMemberName("term")] Term,
    [JsonStringEnumMemberName("correction")] Correction,
    [JsonStringEnumMemberName("supplied")] Supplied,
    [JsonStringEnumMemberName("unclear")] Unclear,
    [JsonStringEnumMemberName("other")] Other
}
