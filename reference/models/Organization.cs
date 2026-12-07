public record Organization
{
    [JsonPropertyName("id")]
    public required string @id { get; init; }
    [JsonPropertyName("name")]
    public required string @name { get; init; }
    [JsonPropertyName("website")]
    public required string? @website { get; init; }
    [JsonPropertyName("created_at")]
    public required string @created_at { get; init; }
}
