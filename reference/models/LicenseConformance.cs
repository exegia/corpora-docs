[JsonConverter(typeof(JsonStringEnumConverter<LicenseConformance>))]
public enum LicenseConformance
{
    [JsonStringEnumMemberName("not reviewed")] NotReviewed,
    [JsonStringEnumMemberName("approved")] Approved,
    [JsonStringEnumMemberName("rejected")] Rejected
}
