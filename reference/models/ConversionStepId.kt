@Serializable
enum class ConversionStepId {
    @SerialName("receive") Receive,
    @SerialName("validate") Validate,
    @SerialName("convert") Convert,
    @SerialName("index") Index
}
