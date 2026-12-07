@Serializable
data class InlineAnnotation(
    val `target`: Reference,
    val `value`: InlineMarkup,
    val `provenance`: Provenance,
)
