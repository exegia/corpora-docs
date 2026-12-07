[JsonConverter(typeof(JsonStringEnumConverter<CorpusType>))]
public enum CorpusType
{
    [JsonStringEnumMemberName("text")] Text,
    [JsonStringEnumMemberName("web")] Web,
    [JsonStringEnumMemberName("parallel")] Parallel,
    [JsonStringEnumMemberName("speech")] Speech,
    [JsonStringEnumMemberName("docs")] Docs
}
