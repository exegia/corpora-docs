@Serializable
enum class ConversionStatus {
    @SerialName("uploading") Uploading,
    @SerialName("queued") Queued,
    @SerialName("converting") Converting,
    @SerialName("validating") Validating,
    @SerialName("ready") Ready,
    @SerialName("success") Success,
    @SerialName("error") Error
}
