public record CorpusTocSection
{
    [JsonPropertyName("title")]
    public required string @title { get; init; }
    [JsonPropertyName("nodes")]
    public required long? @nodes { get; init; }
    [JsonPropertyName("words")]
    public required long? @words { get; init; }
}
