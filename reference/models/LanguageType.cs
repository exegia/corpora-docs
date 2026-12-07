[JsonConverter(typeof(JsonStringEnumConverter<LanguageType>))]
public enum LanguageType
{
    [JsonStringEnumMemberName("hebrew")] Hebrew,
    [JsonStringEnumMemberName("greek")] Greek,
    [JsonStringEnumMemberName("syriac")] Syriac,
    [JsonStringEnumMemberName("arabic")] Arabic,
    [JsonStringEnumMemberName("aramaic")] Aramaic,
    [JsonStringEnumMemberName("protoCuneiform")] ProtoCuneiform,
    [JsonStringEnumMemberName("akkadian")] Akkadian,
    [JsonStringEnumMemberName("ugaritic")] Ugaritic,
    [JsonStringEnumMemberName("pali")] Pali,
    [JsonStringEnumMemberName("latin")] Latin,
    [JsonStringEnumMemberName("dutch")] Dutch,
    [JsonStringEnumMemberName("french")] French,
    [JsonStringEnumMemberName("italian")] Italian,
    [JsonStringEnumMemberName("english")] English
}
