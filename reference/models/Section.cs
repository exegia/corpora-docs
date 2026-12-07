public record Section : Node
{
    [JsonPropertyName("id")]
    public required ulong @id { get; init; }
    [JsonPropertyName("kind")]
    public required string @kind { get; init; }
    [JsonPropertyName("title")]
    public required string? @title { get; init; }
    [JsonPropertyName("children")]
    public required List<Node> @children { get; init; }
    [JsonPropertyName("metadata")]
    public required Metadata @metadata { get; init; }
}
