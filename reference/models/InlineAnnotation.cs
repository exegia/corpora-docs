public record InlineAnnotation
{
    [JsonPropertyName("target")]
    public required Reference @target { get; init; }
    [JsonPropertyName("value")]
    public required InlineMarkup @value { get; init; }
    [JsonPropertyName("provenance")]
    public required Provenance @provenance { get; init; }
}
