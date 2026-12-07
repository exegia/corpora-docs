public record User
{
    [JsonPropertyName("id")]
    public required string @id { get; init; }
    [JsonPropertyName("username")]
    public required string @username { get; init; }
    [JsonPropertyName("email")]
    public required string @email { get; init; }
    [JsonPropertyName("name")]
    public required string? @name { get; init; }
    [JsonPropertyName("avatar_url")]
    public required string? @avatar_url { get; init; }
    [JsonPropertyName("vocation")]
    public required string? @vocation { get; init; }
    [JsonPropertyName("tradition")]
    public required string? @tradition { get; init; }
    [JsonPropertyName("languages")]
    public required string? @languages { get; init; }
    [JsonPropertyName("affiliation")]
    public required string? @affiliation { get; init; }
    [JsonPropertyName("website")]
    public required string? @website { get; init; }
    [JsonPropertyName("bio")]
    public required string? @bio { get; init; }
    [JsonPropertyName("created_at")]
    public required string @created_at { get; init; }
    [JsonPropertyName("updated_at")]
    public required string? @updated_at { get; init; }
}
