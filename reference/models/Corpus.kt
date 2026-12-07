@Serializable
data class Corpus(
    val `id`: String,
    val `documents`: List<Document>,
    val `metadata`: Metadata,
    val `descriptor`: CorpusDescriptor,
)
