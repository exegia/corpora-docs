public record InlineMarkup
{
    [JsonPropertyName("kind")]
    public required InlineKind @kind { get; init; }
    [JsonPropertyName("attributes")]
    public required List<Property> @attributes { get; init; }
}
