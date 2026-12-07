[JsonConverter(typeof(JsonStringEnumConverter<CorpusSource>))]
public enum CorpusSource
{
    [JsonStringEnumMemberName("upload")] Upload,
    [JsonStringEnumMemberName("huggingface")] Huggingface
}
