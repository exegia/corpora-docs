@SerialName("section")
@Serializable
data class Section(
    val `id`: ULong,
    val `kind`: String,
    val `title`: String?,
    val `children`: List<Node>,
    val `metadata`: Metadata,
) : Node
