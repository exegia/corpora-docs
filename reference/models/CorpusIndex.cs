public record CorpusIndex
{
    [JsonPropertyName("toc")]
    public required JsonElement @toc { get; init; }
    [JsonPropertyName("sections")]
    public required IndexSections? @sections { get; init; }
    [JsonPropertyName("node_types")]
    public required List<NodeTypeCount> @node_types { get; init; }
}
