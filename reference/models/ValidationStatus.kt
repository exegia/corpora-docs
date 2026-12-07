@Serializable
enum class ValidationStatus {
    @SerialName("running") Running,
    @SerialName("valid") Valid,
    @SerialName("invalid") Invalid,
    @SerialName("skipped") Skipped
}
