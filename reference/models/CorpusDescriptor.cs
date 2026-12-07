public record CorpusDescriptor
{
    [JsonPropertyName("name")]
    public required string? @name { get; init; }
    [JsonPropertyName("description")]
    public required string? @description { get; init; }
    [JsonPropertyName("language")]
    public required string? @language { get; init; }
    [JsonPropertyName("kind")]
    public required CorpusType? @kind { get; init; }
    [JsonPropertyName("version")]
    public required string? @version { get; init; }
    [JsonPropertyName("licence")]
    public required string? @licence { get; init; }
}
