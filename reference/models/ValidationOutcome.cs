public record ValidationOutcome
{
    [JsonPropertyName("status")]
    public required ValidationStatus @status { get; init; }
    [JsonPropertyName("reasons")]
    public required List<string>? @reasons { get; init; }
    [JsonPropertyName("stats")]
    public required Dictionary<string, long>? @stats { get; init; }
}
