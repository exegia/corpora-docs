public record CorpusPassage
{
    [JsonPropertyName("ref")]
    public required string @ref { get; init; }
    [JsonPropertyName("text")]
    public required string @text { get; init; }
    [JsonPropertyName("node")]
    public required long? @node { get; init; }
    [JsonPropertyName("tokens")]
    public required List<PassageToken>? @tokens { get; init; }
}
