public record Document
{
    [JsonPropertyName("id")]
    public required string @id { get; init; }
    [JsonPropertyName("title")]
    public required string? @title { get; init; }
    [JsonPropertyName("children")]
    public required List<Node> @children { get; init; }
    [JsonPropertyName("metadata")]
    public required Metadata @metadata { get; init; }
    [JsonPropertyName("provenance")]
    public required List<Provenance> @provenance { get; init; }
}
