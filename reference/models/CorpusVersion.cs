public record CorpusVersion
{
    [JsonPropertyName("id")]
    public required string @id { get; init; }
    [JsonPropertyName("label")]
    public required string @label { get; init; }
    [JsonPropertyName("title")]
    public required string @title { get; init; }
    [JsonPropertyName("at")]
    public required string @at { get; init; }
    [JsonPropertyName("current")]
    public required bool @current { get; init; }
    [JsonPropertyName("snapshot_key")]
    public required string? @snapshot_key { get; init; }
    [JsonPropertyName("files")]
    public required List<CorpusVersionFile>? @files { get; init; }
    [JsonPropertyName("notes")]
    public required List<string>? @notes { get; init; }
}
