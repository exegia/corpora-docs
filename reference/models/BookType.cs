[JsonConverter(typeof(JsonStringEnumConverter<BookType>))]
public enum BookType
{
    [JsonStringEnumMemberName("bible")] Bible,
    [JsonStringEnumMemberName("commentary")] Commentary,
    [JsonStringEnumMemberName("lexicon")] Lexicon,
    [JsonStringEnumMemberName("biography")] Biography,
    [JsonStringEnumMemberName("review")] Review,
    [JsonStringEnumMemberName("manuscript")] Manuscript,
    [JsonStringEnumMemberName("tanakh")] Tanakh,
    [JsonStringEnumMemberName("quran")] Quran,
    [JsonStringEnumMemberName("apocrypha")] Apocrypha,
    [JsonStringEnumMemberName("regular")] Regular
}
