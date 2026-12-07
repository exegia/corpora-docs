public record Doc4cfReport
{
    [JsonPropertyName("cache_key")]
    public required string @cache_key { get; init; }
    [JsonPropertyName("source_digest")]
    public required string @source_digest { get; init; }
    [JsonPropertyName("operation")]
    public required string @operation { get; init; }
    [JsonPropertyName("archive_base64")]
    public required string @archive_base64 { get; init; }
    [JsonPropertyName("validation_passed")]
    public required bool? @validation_passed { get; init; }
}
