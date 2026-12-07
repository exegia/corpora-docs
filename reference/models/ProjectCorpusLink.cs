public record ProjectCorpusLink
{
    [JsonPropertyName("project_id")]
    public required string @project_id { get; init; }
    [JsonPropertyName("corpus_id")]
    public required string @corpus_id { get; init; }
    [JsonPropertyName("linked_at")]
    public required string @linked_at { get; init; }
}
