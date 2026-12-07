@Serializable
data class CorpusPassage(
    val `ref`: String,
    val `text`: String,
    val `node`: Long?,
    val `tokens`: List<PassageToken>?,
)
