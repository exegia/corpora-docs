public record Provenance
{
    [JsonPropertyName("method")]
    public required string @method { get; init; }
    [JsonPropertyName("agent")]
    public required string? @agent { get; init; }
    [JsonPropertyName("sources")]
    public required List<Source> @sources { get; init; }
    [JsonPropertyName("derived_from")]
    public required List<Reference> @derived_from { get; init; }
}
