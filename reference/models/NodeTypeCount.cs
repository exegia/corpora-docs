public record NodeTypeCount
{
    [JsonPropertyName("type")]
    public required string @type { get; init; }
    [JsonPropertyName("count")]
    public required long @count { get; init; }
    [JsonPropertyName("avg_slots")]
    public required double? @avg_slots { get; init; }
    [JsonPropertyName("is_slot")]
    public required bool? @is_slot { get; init; }
}
