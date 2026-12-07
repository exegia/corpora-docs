public record Corpus
{
    [JsonPropertyName("id")]
    public required string @id { get; init; }
    [JsonPropertyName("documents")]
    public required List<Document> @documents { get; init; }
    [JsonPropertyName("metadata")]
    public required Metadata @metadata { get; init; }
    [JsonPropertyName("descriptor")]
    public required CorpusDescriptor @descriptor { get; init; }
}
