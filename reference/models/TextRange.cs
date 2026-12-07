public record TextRange
{
    [JsonPropertyName("start")]
    public required uint @start { get; init; }
    [JsonPropertyName("end")]
    public required uint @end { get; init; }
}
