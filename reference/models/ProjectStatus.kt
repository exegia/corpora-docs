@Serializable
enum class ProjectStatus {
    @SerialName("draft") Draft,
    @SerialName("started") Started,
    @SerialName("ready-for-review") ReadyForReview,
    @SerialName("published") Published,
    @SerialName("failed") Failed
}
