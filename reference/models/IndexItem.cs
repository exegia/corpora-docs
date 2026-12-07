public record IndexItem
{
    [JsonPropertyName("title")]
    public required string @title { get; init; }
    [JsonPropertyName("ref")]
    public required string @ref { get; init; }
    [JsonPropertyName("otype")]
    public required string? @otype { get; init; }
    [JsonPropertyName("child_count")]
    public required long? @child_count { get; init; }
    [JsonPropertyName("nodes")]
    public required long? @nodes { get; init; }
    [JsonPropertyName("words")]
    public required long? @words { get; init; }
    [JsonPropertyName("truncated")]
    public required bool? @truncated { get; init; }
    [JsonPropertyName("children")]
    public required List<SectionEntry> @children { get; init; }
}
