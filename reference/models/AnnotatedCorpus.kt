@Serializable
data class AnnotatedCorpus(
    val `format_version`: String,
    val `corpus`: Corpus,
    val `annotations`: List<InlineAnnotation>,
)
