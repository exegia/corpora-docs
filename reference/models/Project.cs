public record Project
{
    [JsonPropertyName("id")]
    public required string @id { get; init; }
    [JsonPropertyName("name")]
    public required string @name { get; init; }
    [JsonPropertyName("description")]
    public required string? @description { get; init; }
    [JsonPropertyName("status")]
    public required ProjectStatus @status { get; init; }
    [JsonPropertyName("type")]
    public required DocumentType? @type { get; init; }
    [JsonPropertyName("language")]
    public required List<LanguageType>? @language { get; init; }
    [JsonPropertyName("category")]
    public required CategoryType? @category { get; init; }
    [JsonPropertyName("creator_id")]
    public required string @creator_id { get; init; }
    [JsonPropertyName("organization_id")]
    public required string? @organization_id { get; init; }
    [JsonPropertyName("created_at")]
    public required string @created_at { get; init; }
    [JsonPropertyName("updated_at")]
    public required string @updated_at { get; init; }
}
