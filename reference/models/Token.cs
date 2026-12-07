public record Token
{
    [JsonPropertyName("text")]
    public required string @text { get; init; }
    [JsonPropertyName("after")]
    public required string @after { get; init; }
}
