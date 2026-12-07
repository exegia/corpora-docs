@Serializable
enum class ConversionStepState {
    @SerialName("pending") Pending,
    @SerialName("active") Active,
    @SerialName("completed") Completed,
    @SerialName("failed") Failed
}
