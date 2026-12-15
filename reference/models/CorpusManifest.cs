public record CorpusManifest
{
    [JsonPropertyName("format")]
    public required string @format { get; init; }
    [JsonPropertyName("name")]
    public required string @name { get; init; }
    [JsonPropertyName("document_type")]
    public required DocumentType @document_type { get; init; }
    [JsonPropertyName("document_type_version")]
    public required string @document_type_version { get; init; }
    [JsonPropertyName("slot_type")]
    public required string @slot_type { get; init; }
    [JsonPropertyName("language")]
    public required string? @language { get; init; }
    [JsonPropertyName("licence")]
    public required string? @licence { get; init; }
    [JsonPropertyName("source_format")]
    public required SourceFormat @source_format { get; init; }
    [JsonPropertyName("source_sha256")]
    public required string @source_sha256 { get; init; }
    [JsonPropertyName("tei_sha256")]
    public required string @tei_sha256 { get; init; }
    [JsonPropertyName("tools")]
    public required Dictionary<string, string> @tools { get; init; }
}
