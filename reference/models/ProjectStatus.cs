[JsonConverter(typeof(JsonStringEnumConverter<ProjectStatus>))]
public enum ProjectStatus
{
    [JsonStringEnumMemberName("draft")] Draft,
    [JsonStringEnumMemberName("started")] Started,
    [JsonStringEnumMemberName("ready-for-review")] ReadyForReview,
    [JsonStringEnumMemberName("published")] Published,
    [JsonStringEnumMemberName("failed")] Failed
}
