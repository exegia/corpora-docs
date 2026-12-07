public record ProjectLicense
{
    [JsonPropertyName("project_id")]
    public required string @project_id { get; init; }
    [JsonPropertyName("licence_id")]
    public required string @licence_id { get; init; }
    [JsonPropertyName("agreed_at")]
    public required string? @agreed_at { get; init; }
    [JsonPropertyName("agreed_by_user_id")]
    public required string? @agreed_by_user_id { get; init; }
}
