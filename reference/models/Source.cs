public record Source
{
    [JsonPropertyName("locator")]
    public required string @locator { get; init; }
    [JsonPropertyName("description")]
    public required string? @description { get; init; }
    [JsonPropertyName("format")]
    public required string? @format { get; init; }
}
