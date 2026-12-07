@Serializable
data class LibraryCorpus(
    val `uid`: String,
    val `name`: String,
    val `language`: String?,
    val `type`: String?,
    val `category`: String?,
    val `version`: String,
    val `available`: Boolean,
)
