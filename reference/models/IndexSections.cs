public record IndexSections
{
    [JsonPropertyName("levels")]
    public required List<string> @levels { get; init; }
    [JsonPropertyName("items")]
    public required List<IndexItem> @items { get; init; }
}
