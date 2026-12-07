public record CorpusDocument
{
    [JsonPropertyName("id")]
    public required string @id { get; init; }
    [JsonPropertyName("project_id")]
    public required string @project_id { get; init; }
    [JsonPropertyName("name")]
    public required string @name { get; init; }
    [JsonPropertyName("source")]
    public required CorpusSource @source { get; init; }
    [JsonPropertyName("path")]
    public required string @path { get; init; }
    [JsonPropertyName("filename")]
    public required string? @filename { get; init; }
    [JsonPropertyName("job_id")]
    public required string? @job_id { get; init; }
    [JsonPropertyName("uploaded_at")]
    public required string @uploaded_at { get; init; }
    [JsonPropertyName("corpus_type")]
    public required CorpusType? @corpus_type { get; init; }
    [JsonPropertyName("source_format")]
    public required string? @source_format { get; init; }
    [JsonPropertyName("licence")]
    public required string? @licence { get; init; }
    [JsonPropertyName("language")]
    public required string? @language { get; init; }
    [JsonPropertyName("size_bytes")]
    public required long? @size_bytes { get; init; }
    [JsonPropertyName("docs_count")]
    public required long? @docs_count { get; init; }
    [JsonPropertyName("nodes")]
    public required long? @nodes { get; init; }
    [JsonPropertyName("words")]
    public required long? @words { get; init; }
    [JsonPropertyName("status")]
    public required DocumentStatus? @status { get; init; }
    [JsonPropertyName("converted_at")]
    public required string? @converted_at { get; init; }
    [JsonPropertyName("description")]
    public required string? @description { get; init; }
    [JsonPropertyName("toc")]
    public required List<CorpusTocSection>? @toc { get; init; }
}
