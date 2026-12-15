[JsonConverter(typeof(JsonStringEnumConverter<DocumentType>))]
public enum DocumentType
{
    [JsonStringEnumMemberName("book")] Book,
    [JsonStringEnumMemberName("scripture")] Scripture,
    [JsonStringEnumMemberName("document")] Document,
    [JsonStringEnumMemberName("letter")] Letter
}
