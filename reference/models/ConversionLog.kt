@Serializable
data class ConversionLog(
    val `step`: ConversionStepId,
    val `text`: String,
    val `tone`: LogTone,
)
