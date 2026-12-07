public record Reference
{
    [JsonPropertyName("corpus")]
    public required string @corpus { get; init; }
    [JsonPropertyName("document")]
    public required string @document { get; init; }
    [JsonPropertyName("node")]
    public required ulong? @node { get; init; }
    [JsonPropertyName("range")]
    public required TextRange? @range { get; init; }
}
