@Serializable
data class CorpusDescriptor(
    val `name`: String?,
    val `description`: String?,
    val `language`: String?,
    val `kind`: CorpusType?,
    val `version`: String?,
    val `licence`: String?,
)
