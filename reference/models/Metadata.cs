public record Metadata
{
    [JsonPropertyName("title")]
    public required string? @title { get; init; }
    [JsonPropertyName("creators")]
    public required List<string> @creators { get; init; }
    [JsonPropertyName("language")]
    public required string? @language { get; init; }
    [JsonPropertyName("publisher")]
    public required string? @publisher { get; init; }
    [JsonPropertyName("date")]
    public required string? @date { get; init; }
    [JsonPropertyName("description")]
    public required string? @description { get; init; }
    [JsonPropertyName("identifier")]
    public required string? @identifier { get; init; }
    [JsonPropertyName("rights")]
    public required string? @rights { get; init; }
    [JsonPropertyName("subjects")]
    public required List<string> @subjects { get; init; }
    [JsonPropertyName("properties")]
    public required List<Property> @properties { get; init; }
}
