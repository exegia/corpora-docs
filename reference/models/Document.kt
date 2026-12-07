@Serializable
data class Document(
    val `id`: String,
    val `title`: String?,
    val `children`: List<Node>,
    val `metadata`: Metadata,
    val `provenance`: List<Provenance>,
)
