public record CorpusCommit
{
    [JsonPropertyName("id")]
    public required string @id { get; init; }
    [JsonPropertyName("document_id")]
    public required string @document_id { get; init; }
    [JsonPropertyName("sha")]
    public required string @sha { get; init; }
    [JsonPropertyName("message")]
    public required string @message { get; init; }
    [JsonPropertyName("author_name")]
    public required string? @author_name { get; init; }
    [JsonPropertyName("author_email")]
    public required string? @author_email { get; init; }
    [JsonPropertyName("branch")]
    public required string? @branch { get; init; }
    [JsonPropertyName("committed_at")]
    public required string? @committed_at { get; init; }
}
