@Serializable
data class Reference(
    val `corpus`: String,
    val `document`: String,
    val `node`: ULong?,
    val `range`: TextRange?,
)
