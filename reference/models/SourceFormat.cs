[JsonConverter(typeof(JsonStringEnumConverter<SourceFormat>))]
public enum SourceFormat
{
    [JsonStringEnumMemberName("epub")] Epub,
    [JsonStringEnumMemberName("html")] Html,
    [JsonStringEnumMemberName("tei")] Tei,
    [JsonStringEnumMemberName("pdf")] Pdf,
    [JsonStringEnumMemberName("plain")] Plain,
    [JsonStringEnumMemberName("tf_zip")] TfZip,
    [JsonStringEnumMemberName("tei_zip")] TeiZip
}
