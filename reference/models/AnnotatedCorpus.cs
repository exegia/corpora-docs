public record AnnotatedCorpus
{
    [JsonPropertyName("format_version")]
    public required string @format_version { get; init; }
    [JsonPropertyName("corpus")]
    public required Corpus @corpus { get; init; }
    [JsonPropertyName("annotations")]
    public required List<InlineAnnotation> @annotations { get; init; }
}
