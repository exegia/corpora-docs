@Serializable
data class InlineMarkup(
    val `kind`: InlineKind,
    val `attributes`: List<Property>,
)
