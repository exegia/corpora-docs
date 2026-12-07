public record PassageToken
{
    [JsonPropertyName("text")]
    public required string @text { get; init; }
    [JsonPropertyName("after")]
    public required string @after { get; init; }
    [JsonPropertyName("node")]
    public required long? @node { get; init; }
}
