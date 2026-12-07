@Serializable
data class ConversionStep(
    val `id`: ConversionStepId,
    val `title`: String,
    val `state`: ConversionStepState,
    val `logs`: List<ConversionLog>,
)
