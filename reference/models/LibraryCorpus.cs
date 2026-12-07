public record LibraryCorpus
{
    [JsonPropertyName("uid")]
    public required string @uid { get; init; }
    [JsonPropertyName("name")]
    public required string @name { get; init; }
    [JsonPropertyName("language")]
    public required string? @language { get; init; }
    [JsonPropertyName("type")]
    public required string? @type { get; init; }
    [JsonPropertyName("category")]
    public required string? @category { get; init; }
    [JsonPropertyName("version")]
    public required string @version { get; init; }
    [JsonPropertyName("available")]
    public required bool @available { get; init; }
}
