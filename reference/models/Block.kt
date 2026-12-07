@SerialName("block")
@Serializable
data class Block(
    val `id`: ULong,
    val `kind`: String,
    val `text`: String,
    val `metadata`: Metadata,
) : Node
