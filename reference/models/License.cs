public record License
{
    [JsonPropertyName("id")]
    public required string @id { get; init; }
    [JsonPropertyName("title")]
    public required string @title { get; init; }
    [JsonPropertyName("url")]
    public required string? @url { get; init; }
    [JsonPropertyName("domain_content")]
    public required bool @domain_content { get; init; }
    [JsonPropertyName("domain_data")]
    public required bool @domain_data { get; init; }
    [JsonPropertyName("domain_software")]
    public required bool @domain_software { get; init; }
    [JsonPropertyName("family")]
    public required string? @family { get; init; }
    [JsonPropertyName("maintainer")]
    public required string? @maintainer { get; init; }
    [JsonPropertyName("status")]
    public required LicenseStatus @status { get; init; }
    [JsonPropertyName("is_generic")]
    public required bool @is_generic { get; init; }
    [JsonPropertyName("legacy_ids")]
    public required List<string>? @legacy_ids { get; init; }
    [JsonPropertyName("od_conformance")]
    public required LicenseConformance? @od_conformance { get; init; }
    [JsonPropertyName("osd_conformance")]
    public required LicenseConformance? @osd_conformance { get; init; }
    [JsonPropertyName("full_text")]
    public required string? @full_text { get; init; }
    [JsonPropertyName("created_at")]
    public required string @created_at { get; init; }
    [JsonPropertyName("updated_at")]
    public required string? @updated_at { get; init; }
}
