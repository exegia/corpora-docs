public record Block : Node
{
    [JsonPropertyName("id")]
    public required ulong @id { get; init; }
    [JsonPropertyName("kind")]
    public required string @kind { get; init; }
    [JsonPropertyName("text")]
    public required string @text { get; init; }
    [JsonPropertyName("metadata")]
    public required Metadata @metadata { get; init; }
}
