public record JobStatusMessage
{
    [JsonPropertyName("id")]
    public required string @id { get; init; }
    [JsonPropertyName("source_format")]
    public required string @source_format { get; init; }
    [JsonPropertyName("name")]
    public required string @name { get; init; }
    [JsonPropertyName("display_name")]
    public required string? @display_name { get; init; }
    [JsonPropertyName("status")]
    public required JobStatus @status { get; init; }
    [JsonPropertyName("created_at")]
    public required long @created_at { get; init; }
    [JsonPropertyName("started_at")]
    public required long? @started_at { get; init; }
    [JsonPropertyName("finished_at")]
    public required long? @finished_at { get; init; }
    [JsonPropertyName("error")]
    public required string? @error { get; init; }
    [JsonPropertyName("logs")]
    public required List<string> @logs { get; init; }
    [JsonPropertyName("last_log")]
    public required string? @last_log { get; init; }
    [JsonPropertyName("result_filename")]
    public required string @result_filename { get; init; }
    [JsonPropertyName("download_ready")]
    public required bool @download_ready { get; init; }
}
