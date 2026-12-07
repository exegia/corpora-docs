@Serializable
data class CorpusCommit(
    val `id`: String,
    val `document_id`: String,
    val `sha`: String,
    val `message`: String,
    val `author_name`: String?,
    val `author_email`: String?,
    val `branch`: String?,
    val `committed_at`: String?,
)
