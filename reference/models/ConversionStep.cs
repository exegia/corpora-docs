public record ConversionStep
{
    [JsonPropertyName("id")]
    public required ConversionStepId @id { get; init; }
    [JsonPropertyName("title")]
    public required string @title { get; init; }
    [JsonPropertyName("state")]
    public required ConversionStepState @state { get; init; }
    [JsonPropertyName("logs")]
    public required List<ConversionLog> @logs { get; init; }
}
