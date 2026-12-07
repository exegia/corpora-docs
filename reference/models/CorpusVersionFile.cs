public record CorpusVersionFile
{
    [JsonPropertyName("path")]
    public required string @path { get; init; }
    [JsonPropertyName("kind")]
    public required VersionFileKind @kind { get; init; }
}
