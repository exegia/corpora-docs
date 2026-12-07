public record CanonicalGraph
{
    [JsonPropertyName("schemaVersion")]
    public required string @schema_version { get; init; }
    [JsonPropertyName("corpus")]
    public Dictionary<string, JsonElement>? @corpus { get; init; }
    [JsonPropertyName("work")]
    public required Dictionary<string, JsonElement> @work { get; init; }
    [JsonPropertyName("edition")]
    public required Dictionary<string, JsonElement> @edition { get; init; }
    [JsonPropertyName("sourceAsset")]
    public required Dictionary<string, JsonElement> @source_asset { get; init; }
    [JsonPropertyName("nodes")]
    public required List<Dictionary<string, JsonElement>> @nodes { get; init; }
    [JsonPropertyName("fragments")]
    public required List<Dictionary<string, JsonElement>> @fragments { get; init; }
}
