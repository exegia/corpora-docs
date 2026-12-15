public record TeiCoverageVerdict
{
    [JsonPropertyName("schema_version")]
    public required string @schema_version { get; init; }
    [JsonPropertyName("passed")]
    public required bool @passed { get; init; }
    [JsonPropertyName("source_sha256")]
    public required string @source_sha256 { get; init; }
    [JsonPropertyName("findings")]
    public required List<Dictionary<string, JsonElement>> @findings { get; init; }
}
