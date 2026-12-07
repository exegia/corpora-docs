public record Property
{
    [JsonPropertyName("key")]
    public required string @key { get; init; }
    [JsonPropertyName("value")]
    public required string @value { get; init; }
}
